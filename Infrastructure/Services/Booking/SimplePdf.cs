using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    internal static class SimplePdf
    {
        private const int LinesPerPage = 50;

        public static byte[] Create(IReadOnlyList<string> lines)
        {
            var pages = lines.Chunk(LinesPerPage).ToList();
            var objects = new List<string>
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                $"<< /Type /Pages /Count {pages.Count} /Kids [{string.Join(" ", pages.Select((_, i) => $"{4 + i * 2} 0 R"))}] >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>"
            };

            for (var i = 0; i < pages.Count; i++)
            {
                var text = new StringBuilder("BT /F1 10 Tf 14 TL 40 800 Td\n");
                foreach (var line in pages[i]) text.Append('(').Append(Escape(line)).Append(") Tj T*\n");
                text.Append("ET");

                objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {5 + i * 2} 0 R >>");
                objects.Add($"<< /Length {text.Length} >>\nstream\n{text}\nendstream");
            }

            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int>();
            for (var i = 0; i < objects.Count; i++)
            {
                offsets.Add(pdf.Length);   // saara content ASCII hai, length = bytes
                pdf.Append($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
            }

            var xref = pdf.Length;
            pdf.Append($"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
            foreach (var offset in offsets) pdf.Append($"{offset:D10} 00000 n \n");
            pdf.Append($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");

            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string Escape(string value)
        {
            var clean = new string(value.Select(c => c is >= ' ' and <= '~' ? c : '?').ToArray());
            if (clean.Length > 85) clean = clean[..85];
            return clean.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        }
    }
}
