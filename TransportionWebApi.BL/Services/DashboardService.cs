using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.Dashboard;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IGenericRepository<Transport>
            _transportRepository;

        private readonly IGenericRepository<Customer>
            _customerRepository;

        private readonly IGenericRepository<TransportOfferHistory>
            _offerRepository;
        private readonly IGenericRepository<TransportAssignment>
    _transportAssignmentRepository;

        public DashboardService(
            IGenericRepository<Transport> transportRepository,
            IGenericRepository<Customer> customerRepository,
            IGenericRepository<TransportOfferHistory> offerRepository,
            IGenericRepository<TransportAssignment> transportAssignmentRepository)
        {
            _transportRepository = transportRepository;
            _customerRepository = customerRepository;
            _offerRepository = offerRepository;
            _transportAssignmentRepository = transportAssignmentRepository;
        }

        #region Summary

        public async Task<DashboardSummaryDto> GetSummaryAsync(
            DashboardSummaryRequest request,
            CancellationToken cancellationToken = default)
        {
            var range = GetDashboardDateRange(request);

            var transportCounts =
                await _transportRepository.GetGroupedCountsAsync(
                    x => x.Status,
                    x => x.CreatedDate >= range.FromUtc &&
                         x.CreatedDate < range.ToUtc,
                    cancellationToken);

            var offerCounts =
                await _offerRepository.GetGroupedCountsAsync(
                    x => x.OfferStatus,
                    x => x.CreatedDate >= range.FromUtc &&
                         x.CreatedDate < range.ToUtc,
                    cancellationToken);

            var totalCustomers =
                await _customerRepository.CountAsync();

            var newCustomers =
                await _customerRepository.CountAsync(
                    x => x.CreatedDate >= range.FromUtc &&
                         x.CreatedDate < range.ToUtc);

            var sentOffers = GetCount(
                offerCounts, OfferStatus.Sent);

            var approvedOffers = GetCount(
                offerCounts, OfferStatus.Approved);

            var rejectedOffers = GetCount(
                offerCounts, OfferStatus.Rejected);

            return new DashboardSummaryDto
            {
                FromDate = range.FromDate,

                ToDate = range.ToDate,

                TotalTransports = transportCounts.Values.Sum(),

                NewTransports = GetCount(
                    transportCounts, TransportStatus.New),

                SentTransports = GetCount(
                    transportCounts, TransportStatus.Sent),

                ApprovedTransports = GetCount(
                    transportCounts, TransportStatus.Approved),

                InProgressTransports = GetCount(
                    transportCounts, TransportStatus.InProgress),

                CompletedTransports = GetCount(
                    transportCounts, TransportStatus.Completed),

                CancelledTransports = GetCount(
                    transportCounts, TransportStatus.Cancelled),

                TotalCustomers = totalCustomers,

                NewCustomers = newCustomers,

                TotalOffers = offerCounts.Values.Sum(),

                DraftOffers = GetCount(
                    offerCounts, OfferStatus.Draft),

                SentOffers = sentOffers,

                ApprovedOffers = approvedOffers,

                RejectedOffers = rejectedOffers,

                OfferConversionRate = CalculateConversionRate(
                    sentOffers,
                    approvedOffers,
                    rejectedOffers),

                GeneratedAt = DateTime.UtcNow
            };
        }

        #endregion

        #region Transport Trend

        public async Task<List<DashboardTransportTrendDto>>
            GetTransportTrendAsync(
                DashboardSummaryRequest request,
                CancellationToken cancellationToken = default)
        {
            var range = GetDashboardDateRange(request);

            var groups = await _transportRepository
                .GetGroupedCountsAsync(
                    x => new
                    {
                        Day = x.CreatedDate.Date,
                        Hour = x.CreatedDate.Hour,
                        x.Status
                    },
                    x => x.CreatedDate >= range.FromUtc &&
                         x.CreatedDate < range.ToUtc,
                    cancellationToken);

            var dailyCounts = groups
                .GroupBy(x => (
                    Date: GetLocalDate(
                        x.Key.Day,
                        x.Key.Hour,
                        range.TimeZone),
                    Status: x.Key.Status))
                .ToDictionary(
                    x => x.Key,
                    x => x.Sum(y => y.Value));

            var result =
                new List<DashboardTransportTrendDto>();

            for (var date = range.FromDate;
                 date <= range.ToDate;
                 date = date.AddDays(1))
            {
                int Count(TransportStatus status)
                {
                    return dailyCounts.TryGetValue(
                        (date, status), out var count)
                        ? count
                        : 0;
                }

                result.Add(new DashboardTransportTrendDto
                {
                    Date = date,

                    TotalTransports = dailyCounts
                        .Where(x => x.Key.Date == date)
                        .Sum(x => x.Value),

                    NewTransports =
                        Count(TransportStatus.New),

                    SentTransports =
                        Count(TransportStatus.Sent),

                    ApprovedTransports =
                        Count(TransportStatus.Approved),

                    InProgressTransports =
                        Count(TransportStatus.InProgress),

                    CompletedTransports =
                        Count(TransportStatus.Completed),

                    CancelledTransports =
                        Count(TransportStatus.Cancelled)
                });
            }

            return result;
        }

        #endregion

        #region Offer Trend

        public async Task<List<DashboardOfferTrendDto>>
            GetOfferTrendAsync(
                DashboardSummaryRequest request,
                CancellationToken cancellationToken = default)
        {
            var range = GetDashboardDateRange(request);

            var groups = await _offerRepository
                .GetGroupedCountsAsync(
                    x => new
                    {
                        Day = x.CreatedDate.Date,
                        Hour = x.CreatedDate.Hour,
                        x.OfferStatus
                    },
                    x => x.CreatedDate >= range.FromUtc &&
                         x.CreatedDate < range.ToUtc,
                    cancellationToken);

            var dailyCounts = groups
                .GroupBy(x => (
                    Date: GetLocalDate(
                        x.Key.Day,
                        x.Key.Hour,
                        range.TimeZone),
                    Status: x.Key.OfferStatus))
                .ToDictionary(
                    x => x.Key,
                    x => x.Sum(y => y.Value));

            var result =
                new List<DashboardOfferTrendDto>();

            for (var date = range.FromDate;
                 date <= range.ToDate;
                 date = date.AddDays(1))
            {
                int Count(OfferStatus status)
                {
                    return dailyCounts.TryGetValue(
                        (date, status), out var count)
                        ? count
                        : 0;
                }

                var draft = Count(OfferStatus.Draft);
                var sent = Count(OfferStatus.Sent);
                var approved = Count(OfferStatus.Approved);
                var rejected = Count(OfferStatus.Rejected);

                result.Add(new DashboardOfferTrendDto
                {
                    Date = date,

                    TotalOffers = dailyCounts
                        .Where(x => x.Key.Date == date)
                        .Sum(x => x.Value),

                    DraftOffers = draft,

                    SentOffers = sent,

                    ApprovedOffers = approved,

                    RejectedOffers = rejected,

                    ConversionRate = CalculateConversionRate(
                        sent,
                        approved,
                        rejected)
                });
            }

            return result;
        }

        #endregion

        #region Helpers

        private static int GetCount<TKey>(
            Dictionary<TKey, int> counts,
            TKey key)
            where TKey : notnull
        {
            return counts.TryGetValue(key, out var count)
                ? count
                : 0;
        }

        private static decimal? CalculateConversionRate(
            int sent,
            int approved,
            int rejected)
        {
            var total = sent + approved + rejected;

            return total == 0
                ? null
                : Math.Round(approved * 100m / total, 2);
        }

        private static TimeZoneInfo GetGermanyTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(
                    "Europe/Berlin");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById(
                    "W. Europe Standard Time");
            }
        }

        private static DateOnly GetLocalDate(
            DateTime utcDay,
            int utcHour,
            TimeZoneInfo timeZone)
        {
            var utcDateTime = DateTime.SpecifyKind(
                utcDay.AddHours(utcHour),
                DateTimeKind.Utc);

            return DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(
                    utcDateTime,
                    timeZone));
        }

        private static (
            DateOnly FromDate,
            DateOnly ToDate,
            DateTime FromUtc,
            DateTime ToUtc,
            TimeZoneInfo TimeZone)
            GetDashboardDateRange(
                DashboardSummaryRequest request)
        {
            var timeZone = GetGermanyTimeZone();

            var today = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.UtcNow,
                    timeZone));

            var minimumDate = new DateOnly(2000, 1, 1);

            var maximumDate = new DateOnly(9998, 12, 31);

            var toDate = request.ToDate ?? today;

            if (toDate < minimumDate ||
                toDate > maximumDate)
            {
                throw new ValidationException(
    ApiMessageKeys.InvalidEndDate);
            }

            var fromDate = request.FromDate
                ?? toDate.AddDays(-29);

            if (!request.FromDate.HasValue &&
                fromDate < minimumDate)
            {
                fromDate = minimumDate;
            }

            if (fromDate < minimumDate)
            {
                throw new ValidationException(
    ApiMessageKeys.InvalidEndDate);
            }

            if (fromDate > toDate)
            {
                throw new ValidationException(
     ApiMessageKeys.InvalidDateRangeOrder);
            }

            if (toDate.DayNumber - fromDate.DayNumber >= 366)
            {
                throw new ValidationException(
    ApiMessageKeys.DateRangeTooLong);
            }

            var fromUtc = TimeZoneInfo.ConvertTimeToUtc(
                fromDate.ToDateTime(TimeOnly.MinValue),
                timeZone);

            var toUtc = TimeZoneInfo.ConvertTimeToUtc(
                toDate.AddDays(1)
                    .ToDateTime(TimeOnly.MinValue),
                timeZone);

            return (
                fromDate,
                toDate,
                fromUtc,
                toUtc,
                timeZone);
        }

        #endregion

        #region Company Statistics

        public async Task<List<DashboardCompanyStatisticsDto>>
            GetCompanyStatisticsAsync(
                DashboardSummaryRequest request,
                CancellationToken cancellationToken = default)
        {
            var range = GetDashboardDateRange(request);

            var groups = await _transportAssignmentRepository
                .GetGroupedCountsAsync(
                    x => new
                    {
                        x.CompanyId,
                        CompanyName = x.Company.Name,
                        CompanyCode = x.Company.Code,
                        TransportStatus = x.Transport.Status
                    },
                    x => x.IsCurrent &&
                         !x.Transport.IsDeleted &&
                         !x.Company.IsDeleted &&
                         x.Transport.CreatedDate >= range.FromUtc &&
                         x.Transport.CreatedDate < range.ToUtc,
                    cancellationToken);

            return groups
                .GroupBy(x => new
                {
                    x.Key.CompanyId,
                    x.Key.CompanyName,
                    x.Key.CompanyCode
                })
                .Select(group =>
                {
                    int Count(TransportStatus status)
                    {
                        return group
                            .Where(x => x.Key.TransportStatus == status)
                            .Sum(x => x.Value);
                    }

                    var completed = Count(TransportStatus.Completed);
                    var cancelled = Count(TransportStatus.Cancelled);

                    var closed = completed + cancelled;

                    return new DashboardCompanyStatisticsDto
                    {
                        CompanyId = group.Key.CompanyId,

                        CompanyName = group.Key.CompanyName,

                        CompanyCode = group.Key.CompanyCode,

                        TotalTransports = group.Sum(x => x.Value),

                        NewTransports =
                            Count(TransportStatus.New),

                        SentTransports =
                            Count(TransportStatus.Sent),

                        ApprovedTransports =
                            Count(TransportStatus.Approved),

                        InProgressTransports =
                            Count(TransportStatus.InProgress),

                        CompletedTransports = completed,

                        CancelledTransports = cancelled,

                        CompletionRate = closed == 0
                            ? null
                            : Math.Round(
                                completed * 100m / closed, 2)
                    };
                })
                .OrderByDescending(x => x.TotalTransports)
                .ThenBy(x => x.CompanyName)
                .ThenBy(x => x.CompanyId)
                .ToList();
        }

        #endregion

        #region Personnel Statistics

        public async Task<List<DashboardPersonnelStatisticsDto>>
            GetPersonnelStatisticsAsync(
                DashboardSummaryRequest request,
                CancellationToken cancellationToken = default)
        {
            var range = GetDashboardDateRange(request);

            var groups = await _transportRepository
                .GetGroupedCountsAsync(
                    x => new
                    {
                        PersonnelId = x.AssignedUser!.Id,

                        FirstName = x.AssignedUser.FirstName,

                        LastName = x.AssignedUser.LastName,

                        IsActive = x.AssignedUser.IsActive,

                        x.Status
                    },
                    x => x.AssignedUserId.HasValue &&
                         x.AssignedUser != null &&
                         !x.AssignedUser.IsDeleted &&
                         x.CreatedDate >= range.FromUtc &&
                         x.CreatedDate < range.ToUtc,
                    cancellationToken);

            return groups
                .GroupBy(x => new
                {
                    x.Key.PersonnelId,
                    x.Key.FirstName,
                    x.Key.LastName,
                    x.Key.IsActive
                })
                .Select(group =>
                {
                    int Count(TransportStatus status)
                    {
                        return group
                            .Where(x => x.Key.Status == status)
                            .Sum(x => x.Value);
                    }

                    var newTransports =
                        Count(TransportStatus.New);

                    var sentTransports =
                        Count(TransportStatus.Sent);

                    var approvedTransports =
                        Count(TransportStatus.Approved);

                    var inProgressTransports =
                        Count(TransportStatus.InProgress);

                    var completedTransports =
                        Count(TransportStatus.Completed);

                    var cancelledTransports =
                        Count(TransportStatus.Cancelled);

                    var closedTransports =
                        completedTransports + cancelledTransports;

                    return new DashboardPersonnelStatisticsDto
                    {
                        PersonnelId = group.Key.PersonnelId,

                        FirstName = group.Key.FirstName,

                        LastName = group.Key.LastName,

                        FullName =
                            $"{group.Key.FirstName} {group.Key.LastName}".Trim(),

                        IsActive = group.Key.IsActive,

                        TotalTransports = group.Sum(x => x.Value),

                        ActiveTransports =
                            newTransports +
                            sentTransports +
                            approvedTransports +
                            inProgressTransports,

                        NewTransports = newTransports,

                        SentTransports = sentTransports,

                        ApprovedTransports = approvedTransports,

                        InProgressTransports = inProgressTransports,

                        CompletedTransports = completedTransports,

                        CancelledTransports = cancelledTransports,

                        CompletionRate = closedTransports == 0
                            ? null
                            : Math.Round(
                                completedTransports * 100m /
                                closedTransports, 2)
                    };
                })
                .OrderByDescending(x => x.TotalTransports)
                .ThenBy(x => x.FullName)
                .ThenBy(x => x.PersonnelId)
                .ToList();
        }

        #endregion
        #region Upcoming Transports

        public async Task<List<DashboardUpcomingTransportDto>>
            GetUpcomingTransportsAsync(
                DashboardUpcomingTransportsRequest request,
                CancellationToken cancellationToken = default)
        {
            if (request.Days < 1 || request.Days > 90)
            {
                throw new ValidationException(
    ApiMessageKeys.UpcomingDaysOutOfRange);
            }

            if (request.Limit < 1 || request.Limit > 100)
            {
                throw new ValidationException(
     ApiMessageKeys.UpcomingLimitOutOfRange);
            }

            var now = DateTime.UtcNow;

            var timeZone = GetGermanyTimeZone();

            var today = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(
                    now, timeZone));

            var fromUtc = TimeZoneInfo.ConvertTimeToUtc(
                today.ToDateTime(TimeOnly.MinValue),
                timeZone);

            var toUtc = TimeZoneInfo.ConvertTimeToUtc(
                today.AddDays(request.Days)
                    .ToDateTime(TimeOnly.MinValue),
                timeZone);

            var result = await _transportRepository.GetTopAsync(
                request.Limit,

                query => query
                    .OrderBy(x => x.TargetPickupDate)
                    .ThenBy(x => x.Id),

                x => new DashboardUpcomingTransportDto
                {
                    TransportId = x.Id,

                    TransportNumber = x.TransportNumber,

                    CustomerId = x.CustomerId,

                    CustomerDisplayName =
                        x.Customer.CustomerType == CustomerType.Corporate
                            ? x.Customer.CompanyName ?? string.Empty
                            : (
                                (x.Customer.FirstName ?? string.Empty) +
                                " " +
                                (x.Customer.LastName ?? string.Empty)
                              ).Trim(),

                    AssignedUserId = x.AssignedUserId,

                    AssignedUserName =
                        x.AssignedUser == null ||
                        x.AssignedUser.IsDeleted
                            ? null
                            : (
                                x.AssignedUser.FirstName +
                                " " +
                                x.AssignedUser.LastName
                              ).Trim(),

                    CompanyName = x.Assignments
                        .Where(a =>
                            a.IsCurrent &&
                            !a.IsDeleted &&
                            !a.Company.IsDeleted)
                        .Select(a => a.Company.Name)
                        .FirstOrDefault(),

                    TransportType = x.TransportType,

                    TransportScope = x.TransportScope,

                    Status = x.Status,

                    TargetPickupDate = x.TargetPickupDate,

                    TargetDeliveryDate = x.TargetDeliveryDate
                },

                x => x.TargetPickupDate.HasValue &&
                     x.TargetPickupDate.Value >= fromUtc &&
                     x.TargetPickupDate.Value < toUtc &&
                     !x.ActualPickupDate.HasValue &&
                     !x.Customer.IsDeleted &&
                     x.Status != TransportStatus.Completed &&
                     x.Status != TransportStatus.Cancelled,

                cancellationToken);

            foreach (var item in result)
            {
                if (item.TargetPickupDate.HasValue)
                {
                    item.TargetPickupDate = DateTime.SpecifyKind(
                        item.TargetPickupDate.Value,
                        DateTimeKind.Utc);

                    item.IsOverdue =
                        item.TargetPickupDate.Value < now;
                }

                if (item.TargetDeliveryDate.HasValue)
                {
                    item.TargetDeliveryDate = DateTime.SpecifyKind(
                        item.TargetDeliveryDate.Value,
                        DateTimeKind.Utc);
                }
            }

            return result;
        }

        #endregion
    }
}