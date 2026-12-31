using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingUnitOfWork
    {
        Task SaveChangesAsync(CancellationToken ct);
        Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> action, CancellationToken ct);
    }
}
