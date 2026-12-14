using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers
{
    public class ListCustomersQueryHandler : IRequestHandler<ListCustomersQuery, OperationResult<PagedResult<CustomerDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCustomersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CustomerDto>>> Handle(ListCustomersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CustomerDto>>();
            result.Value = PagedResult<CustomerDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi ei saa kunagi olla -> ei pöördu andmebaasi poole
            if (request.MaxOrderCount < 0)
            {
                return result;
            }

            if (request.MinOrderCount > request.MaxOrderCount)
            {
                return result;
            }

            if (request.HasOrders == false && request.MinOrderCount > 0)
            {
                // Kliendil ei tohi olla tellimusi, aga neid peaks olema vähemalt 1
                return result;
            }

            if (request.HasOrders == true && request.MaxOrderCount == 0)
            {
                // Kliendil peab olema tellimusi, aga lubatud on maksimaalselt 0
                return result;
            }

            var query = _dbContext.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(c => c.Name.Contains(search) || c.Email.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(c => c.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var email = request.Email.Trim();
                query = query.Where(c => c.Email.Contains(email));
            }

            if (request.MinOrderCount.HasValue)
            {
                var min = request.MinOrderCount.Value;
                query = query.Where(c => _dbContext.Orders.Count(o => o.CustomerId == c.Id) >= min);
            }

            if (request.MaxOrderCount.HasValue)
            {
                var max = request.MaxOrderCount.Value;
                query = query.Where(c => _dbContext.Orders.Count(o => o.CustomerId == c.Id) <= max);
            }

            if (request.HasOrders.HasValue)
            {
                if (request.HasOrders.Value)
                {
                    query = query.Where(c => _dbContext.Orders.Any(o => o.CustomerId == c.Id));
                }
                else
                {
                    query = query.Where(c => !_dbContext.Orders.Any(o => o.CustomerId == c.Id));
                }
            }

            result.Value = await query
                .OrderBy(c => c.Name)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    OrderCount = _dbContext.Orders.Count(o => o.CustomerId == c.Id)
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return result;
        }
    }
}
