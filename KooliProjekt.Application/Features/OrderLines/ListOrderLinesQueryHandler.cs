using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class ListOrderLinesQueryHandler : IRequestHandler<ListOrderLinesQuery, OperationResult<PagedResult<OrderLineDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOrderLinesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<OrderLineDto>>> Handle(ListOrderLinesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OrderLineDto>>();
            result.Value = PagedResult<OrderLineDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi ei saa kunagi olla -> ei pöördu andmebaasi poole
            if (request.OrderId <= 0 || request.ProductId <= 0)
            {
                return result;
            }

            if (request.MaxQuantity < 0 || request.MinQuantity > request.MaxQuantity)
            {
                return result;
            }

            if (request.MaxUnitPrice < 0 || request.MinUnitPrice > request.MaxUnitPrice)
            {
                return result;
            }

            if (request.MaxLineTotal < 0 || request.MinLineTotal > request.MaxLineTotal)
            {
                return result;
            }

            var query = _dbContext.OrderLines.AsQueryable();

            if (request.OrderId.HasValue)
            {
                query = query.Where(l => l.OrderId == request.OrderId.Value);
            }

            if (request.ProductId.HasValue)
            {
                query = query.Where(l => l.ProductId == request.ProductId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.ProductName))
            {
                var productName = request.ProductName.Trim();
                query = query.Where(l => l.Product.Name.Contains(productName));
            }

            if (request.MinQuantity.HasValue)
            {
                query = query.Where(l => l.Quantity >= request.MinQuantity.Value);
            }

            if (request.MaxQuantity.HasValue)
            {
                query = query.Where(l => l.Quantity <= request.MaxQuantity.Value);
            }

            if (request.MinUnitPrice.HasValue)
            {
                query = query.Where(l => l.UnitPrice >= request.MinUnitPrice.Value);
            }

            if (request.MaxUnitPrice.HasValue)
            {
                query = query.Where(l => l.UnitPrice <= request.MaxUnitPrice.Value);
            }

            if (request.MinLineTotal.HasValue)
            {
                query = query.Where(l => l.Quantity * l.UnitPrice >= request.MinLineTotal.Value);
            }

            if (request.MaxLineTotal.HasValue)
            {
                query = query.Where(l => l.Quantity * l.UnitPrice <= request.MaxLineTotal.Value);
            }

            result.Value = await query
                .OrderBy(l => l.OrderId)
                .ThenBy(l => l.Id)
                .Select(l => new OrderLineDto
                {
                    Id = l.Id,
                    OrderId = l.OrderId,
                    ProductId = l.ProductId,
                    ProductName = l.Product.Name,
                    ProductPhoto = l.Product.Photo,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    LineTotal = l.Quantity * l.UnitPrice
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return result;
        }
    }
}
