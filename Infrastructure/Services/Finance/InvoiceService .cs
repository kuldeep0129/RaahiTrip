using Application.Common.Exceptions;
using Application.Dtos.Common;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Finance;
using Infrastructure.Persistence;
using Infrastructure.Services.Booking;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{

    public sealed class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _db;
        private readonly FinanceSettings _settings;

        public InvoiceService(ApplicationDbContext db, IOptions<FinanceSettings> settings)
        {
            _db = db;
            _settings = settings.Value;
        }

        private IQueryable<Invoices> Scoped(string? customerId)
        {
            var query = _db.Invoices.AsNoTracking().Where(i => i.IsActive);
            return customerId == null ? query : query.Where(i => i.Booking!.UserId == customerId);
        }

        private static IQueryable<InvoiceDto> Project(IQueryable<Invoices> query) =>
            query.Select(i => new InvoiceDto(i.Id, i.InvoiceNumber, i.InvoiceDate, i.BookingId, i.Booking!.BookingNumber,
                i.CustomerGSTIN, i.TaxableAmount, i.CGST, i.SGST, i.IGST, i.TotalAmount));

        public Task<PagedResult<InvoiceDto>> ListAsync(FinanceQuery q, string? customerId, CancellationToken ct)
        {
            var query = Scoped(customerId);
            if (q.FromDate != null) query = query.Where(i => i.InvoiceDate >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(i => i.InvoiceDate <= q.ToDate.Value.Date);
            if (!string.IsNullOrWhiteSpace(q.Search))
                query = query.Where(i => i.InvoiceNumber.Contains(q.Search) || i.Booking!.BookingNumber.Contains(q.Search));

            return Project(query.OrderByDescending(i => i.Id)).PageAsync(q, ct);
        }

        public async Task<InvoiceDto> GetAsync(int id, string? customerId, CancellationToken ct) =>
            await Project(Scoped(customerId).Where(i => i.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Invoice not found.");

        public Task<InvoiceDto> GenerateAsync(int bookingId, GenerateInvoiceDto dto, string adminId, CancellationToken ct) =>
            _db.InTransactionAsync(async () =>
            {
                var booking = await _db.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == bookingId && b.IsActive, ct)
                              ?? throw new NotFoundException("Booking not found.");

                if (booking.BookingStatus is not (nameof(BookingStatus.Confirmed) or nameof(BookingStatus.Completed)
                        or nameof(BookingStatus.NoShow)) || booking.PaidAmount < booking.GrandTotal)
                    throw new ConflictException("Invoice needs a confirmed and fully paid booking.");

                if (await _db.Invoices.AnyAsync(i => i.BookingId == bookingId && i.IsActive, ct))
                    throw new ConflictException("Invoice already exists for this booking.");

                var today = FinanceSupport.IstToday;
                var year = today.Month >= 4 ? today.Year : today.Year - 1;   // Indian financial year
                var cgst = FinanceSupport.Money(booking.TaxAmount / 2);
                var number = FinanceSupport.NewNumber($"INV{year % 100:D2}{(year + 1) % 100:D2}-");

                var invoice = new Invoices
                {
                    BookingId = bookingId,
                    InvoiceNumber = number,
                    InvoiceDate = today,
                    CustomerGSTIN = dto.CustomerGstin,
                    TaxableAmount = booking.GrandTotal - booking.TaxAmount,
                    CGST = cgst,                       // hotel stay: place of supply = property state
                    SGST = booking.TaxAmount - cgst,
                    IGST = 0,
                    TotalAmount = booking.GrandTotal,
                    InvoicePath = $"generated/{number}.pdf",   // PDF download ke time banta hai
                    CreateBy = adminId
                };
                _db.Invoices.Add(invoice);
                await _db.SaveChangesAsync(ct);
                return await GetAsync(invoice.Id, null, ct);
            }, ct);

        public async Task<PdfFileDto> DownloadAsync(int id, string? customerId, CancellationToken ct)
        {
            var i = await GetAsync(id, customerId, ct);
            static string M(decimal v) => v.ToString("0.00", CultureInfo.InvariantCulture);

            var lines = new[]
            {
                $"{_settings.CompanyName} - TAX INVOICE",
                $"GSTIN          : {_settings.CompanyGstin}",
                "",
                $"Invoice No     : {i.InvoiceNumber}",
                $"Invoice Date   : {i.InvoiceDate:dd-MM-yyyy}",
                $"Booking No     : {i.BookingNumber}",
                $"Customer GSTIN : {i.CustomerGstin ?? "-"}",
                "",
                $"Taxable Amount : INR {M(i.TaxableAmount)}",
                $"CGST           : INR {M(i.Cgst)}",
                $"SGST           : INR {M(i.Sgst)}",
                $"IGST           : INR {M(i.Igst)}",
                $"Total          : INR {M(i.TotalAmount)}"
            };
            return new PdfFileDto(SimplePdf.Create(lines), $"{i.InvoiceNumber}.pdf");
        }
    }
}
