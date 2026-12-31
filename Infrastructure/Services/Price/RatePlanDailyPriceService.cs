using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Repository.Price;
using Application.Interface.Services.Price;
using Domain.Entity.Model.Pricing;
using static Infrastructure.Services.Price.PricingReply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Price
{
    public class RatePlanDailyPriceService : IRatePlanDailyPriceService
    {
        // BasePrice me kitne log shamil hain (apne RoomType ke hisaab se badlein)
        private const int IncludedAdults = 2;
        private const int IncludedChildren = 0;

        private readonly IRatePlanRepository _repo;

        public RatePlanDailyPriceService(IRatePlanRepository repo) => _repo = repo;

        private static DateTime Today => DateTime.UtcNow.AddHours(5.5).Date;   // India date

        public async Task<ApiResponse<object>> BulkCreateAsync(DailyPriceRangeDto dto, string? ownerId, CancellationToken ct)
        {
            var error = await ValidateAsync(dto, ownerId, ct);
            if (error != null) return error;

            var from = dto.FromDate.Date;
            var to = dto.ToDate.Date;
            var existing = await _repo.GetPricesAsync(dto.RatePlanId, from, to, ct);
            if (existing.Any(x => x.IsActive)) return Fail(409, AppMessages.DailyPriceAlreadyExists);

            var byDate = existing.ToLookup(x => x.PriceDate.Date);
            var saved = new List<RatePlanDailyPrice>();

            for (var date = from; date <= to; date = date.AddDays(1))
            {
                var price = byDate[date].FirstOrDefault();   // soft deleted row dobara use
                if (price == null)
                {
                    price = new RatePlanDailyPrice { RatePlanId = dto.RatePlanId, PriceDate = date };
                    await _repo.AddAsync(price, ct);
                }
                Map(dto, price);
                price.IsActive = true;
                saved.Add(price);
            }

            await _repo.SaveChangesAsync(ct);
            return Ok(saved.Select(ToDto).ToList(), AppMessages.RecordCreated, 201);
        }

        public async Task<ApiResponse<object>> BulkUpdateAsync(DailyPriceRangeDto dto, string? ownerId, CancellationToken ct)
        {
            var error = await ValidateAsync(dto, ownerId, ct);
            if (error != null) return error;

            var prices = (await _repo.GetPricesAsync(dto.RatePlanId, dto.FromDate.Date, dto.ToDate.Date, ct))
                .Where(x => x.IsActive).ToList();
            if (prices.Count == 0) return Fail(404, AppMessages.RecordNotFound);

            foreach (var price in prices) Map(dto, price);
            await _repo.SaveChangesAsync(ct);

            return Ok(prices.Select(ToDto).ToList(), AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> GetByIdAsync(int id, string? ownerId, CancellationToken ct)
        {
            var price = await _repo.GetPriceAsync(id, ownerId, ct);
            return price == null
                ? Fail(404, AppMessages.RecordNotFound)
                : Ok(ToDto(price), AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, int? ratePlanId, DateTime? from, DateTime? to, string? ownerId, CancellationToken ct)
        {
            if (!ValidPage(dto)) return Fail(400, AppMessages.InvalidPaginationParemeters);
            if (from > to) return Fail(400, AppMessages.InvalidDateRange);

            var result = await _repo.GetPriceListAsync(dto, ratePlanId, from?.Date, to?.Date, ownerId, false, ct);
            return Page(result);
        }

        public async Task<ApiResponse<object>> GetAvailableAsync(PaginationRequestDto dto, int ratePlanId, DateTime? from, DateTime? to, CancellationToken ct)
        {
            if (!ValidPage(dto)) return Fail(400, AppMessages.InvalidPaginationParemeters);

            if (await _repo.GetPlanAsync(ratePlanId, null, true, ct) == null)
                return Fail(404, AppMessages.RecordNotFound);

            var start = from?.Date > Today ? from.Value.Date : Today;
            var result = await _repo.GetPriceListAsync(dto, ratePlanId, start, to?.Date, null, true, ct);
            return Page(result);
        }

        public async Task<ApiResponse<object>> CalculateAsync(int ratePlanId, DateTime checkIn, DateTime checkOut, int adults, int children, CancellationToken ct)
        {
            checkIn = checkIn.Date;
            checkOut = checkOut.Date;
            var nights = (checkOut - checkIn).Days;

            if (checkIn < Today || nights is < 1 or > 30) return Fail(400, AppMessages.InvalidDateRange);
            if (adults is < 1 or > 10 || children is < 0 or > 10) return Fail(400, AppMessages.InvalidGuestCount);

            var plan = await _repo.GetPlanAsync(ratePlanId, null, true, ct);
            if (plan == null) return Fail(404, AppMessages.RecordNotFound);

            if (nights < plan.MinimumNights || nights > plan.MaximumNights)
                return Fail(400, AppMessages.StayLengthNotAllowed);

            // check-out wali raat count nahi hoti
            var prices = (await _repo.GetPricesAsync(ratePlanId, checkIn, checkOut.AddDays(-1), ct))
                .Where(x => x.IsActive && !x.IsClosed).ToList();

            if (prices.Count != nights) return Fail(409, AppMessages.StayNotAvailable);
            if (nights < prices[0].MinimumStay) return Fail(400, AppMessages.StayLengthNotAllowed);

            var breakup = prices.Select(p =>
            {
                var extraAdult = Math.Max(0, adults - IncludedAdults) * p.ExtraAdultPrice;
                var extraChild = Math.Max(0, children - IncludedChildren) * p.ExtraChildPrice;
                var extra = extraAdult + extraChild;
                var tax = Math.Round((p.BasePrice + extra) * p.TaxPercentage / 100, 2, MidpointRounding.AwayFromZero);
                return new NightPriceDto
                {
                    Date = p.PriceDate,
                    BasePrice = p.BasePrice,
                    ExtraCharges = extra,
                    ExtraAdultPrice = extraAdult,
                    ExtraChildPrice = extraChild,
                    TaxPercentage = p.TaxPercentage,
                    Tax = tax,
                    Total = p.BasePrice + extra + tax
                };
            }).ToList();

            var data = new StayPriceDto
            {
                RatePlanId = ratePlanId,
                Nights = nights,
                SubTotal = breakup.Sum(x => x.BasePrice + x.ExtraCharges),
                TaxTotal = breakup.Sum(x => x.Tax),
                GrandTotal = breakup.Sum(x => x.Total),
                Breakup = breakup
            };
            return Ok(data, AppMessages.RecordFetchSuccess);
        }

        private async Task<ApiResponse<object>?> ValidateAsync(DailyPriceRangeDto dto, string? ownerId, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);

            if (dto.FromDate.Date < Today || dto.ToDate.Date < dto.FromDate.Date ||
                (dto.ToDate.Date - dto.FromDate.Date).Days > 365)
                return Fail(400, AppMessages.InvalidDateRange);

            if (dto.BasePrice <= 0 || dto.ExtraAdultPrice < 0 || dto.ExtraChildPrice < 0 ||
                dto.TaxPercentage is < 0 or > 100 || dto.MinimumStay < 1)
                return Fail(400, AppMessages.InvalidDailyPrice);

            var plan = await _repo.GetPlanAsync(dto.RatePlanId, ownerId, false, ct);
            return plan == null || !plan.IsActive ? Fail(404, AppMessages.RecordNotFound) : null;
        }

        private static void Map(DailyPriceRangeDto dto, RatePlanDailyPrice p)
        {
            p.BasePrice = dto.BasePrice;
            p.ExtraAdultPrice = dto.ExtraAdultPrice;
            p.ExtraChildPrice = dto.ExtraChildPrice;
            p.TaxPercentage = dto.TaxPercentage;
            p.IsClosed = dto.IsClosed;
            p.MinimumStay = dto.MinimumStay;
        }

        private static ApiResponse<object> Page(PagedResult<RatePlanDailyPrice> result) =>
            Ok(new PagedResult<DailyPriceResponseDto>
            {
                Items = result.Items.Select(ToDto).ToList(),
                TotalRecords = result.TotalRecords
            }, AppMessages.RecordFetchSuccess);

        private static DailyPriceResponseDto ToDto(RatePlanDailyPrice p) => new()
        {
            Id = p.Id,
            RatePlanId = p.RatePlanId,
            PriceDate = p.PriceDate,
            BasePrice = p.BasePrice,
            ExtraAdultPrice = p.ExtraAdultPrice,
            ExtraChildPrice = p.ExtraChildPrice,
            TaxPercentage = p.TaxPercentage,
            IsClosed = p.IsClosed,
            MinimumStay = p.MinimumStay
        };

    }
}
