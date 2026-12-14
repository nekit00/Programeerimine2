using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQueryHandler : IRequestHandler<ListOrdersQuery, OperationResult<PagedResult<OrderDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOrdersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<OrderDto>>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OrderDto>>();
            result.Value = PagedResult<OrderDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi ei saa kunagi olla -> ei pöördu andmebaasi poole
            if (request.CustomerId <= 0)
            {
                return result;
            }

            if (request.MaxTotal < 0)
            {
                return result;
            }

            if (request.MinTotal > request.MaxTotal)
            {
                return result;
            }

            if (request.HasLines == false && request.MinTotal > 0)
            {
                // Tühja tellimuse kogusumma on 0, aga nõutakse summat > 0
                return result;
            }

            // OrderDateTo on kaasa arvatud kogu päev, seega ülempiir on järgmise päeva algus
            var orderDateToExclusive = request.OrderDateTo?.Date.AddDays(1);

            if (request.OrderDateFrom.HasValue && orderDateToExclusive.HasValue
                && request.OrderDateFrom.Value >= orderDateToExclusive.Value)
            {
                return result;
            }

            var query = _dbContext.Orders.AsQueryable();

            if (request.CustomerId.HasValue)
            {
                query = query.Where(o => o.CustomerId == request.CustomerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                var status = request.Status.Trim();
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(request.CustomerName))
            {
                var customerName = request.CustomerName.Trim();
                query = query.Where(o => o.Customer.Name.Contains(customerName));
            }

            if (request.OrderDateFrom.HasValue)
            {
                var from = request.OrderDateFrom.Value;
                query = query.Where(o => o.OrderDate >= from);
            }

            if (orderDateToExclusive.HasValue)
            {
                var to = orderDateToExclusive.Value;
                query = query.Where(o => o.OrderDate < to);
            }

            if (request.MinTotal.HasValue)
            {
                var minTotal = request.MinTotal.Value;
                query = query.Where(o => _dbContext.OrderLines
                    .Where(l => l.OrderId == o.Id)
                    .Sum(l => l.Quantity * l.UnitPrice) >= minTotal);
            }

            if (request.MaxTotal.HasValue)
            {
                var maxTotal = request.MaxTotal.Value;
                query = query.Where(o => _dbContext.OrderLines
                    .Where(l => l.OrderId == o.Id)
                    .Sum(l => l.Quantity * l.UnitPrice) <= maxTotal);
            }

            if (request.HasLines.HasValue)
            {
                if (request.HasLines.Value)
                {
                    query = query.Where(o => _dbContext.OrderLines.Any(l => l.OrderId == o.Id));
                }
                else
                {
                    query = query.Where(o => !_dbContext.OrderLines.Any(l => l.OrderId == o.Id));
                }
            }

            // Uuemad tellimused eespool
            result.Value = await query
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    CustomerId = o.CustomerId,
                    CustomerName = o.Customer.Name,
                    ItemCount = _dbContext.OrderLines.Where(l => l.OrderId == o.Id).Sum(l => l.Quantity),
                    Total = _dbContext.OrderLines.Where(l => l.OrderId == o.Id).Sum(l => l.Quantity * l.UnitPrice)
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return result;
        }
    }
}
