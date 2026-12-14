using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Products
{
    public class ListProductsQueryHandler : IRequestHandler<ListProductsQuery, OperationResult<PagedResult<ProductDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListProductsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<ProductDto>>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ProductDto>>();
            result.Value = PagedResult<ProductDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi ei saa kunagi olla -> ei pöördu andmebaasi poole
            if (request.ClassId <= 0)
            {
                return result;
            }

            if (request.MaxPrice < 0)
            {
                return result;
            }

            if (request.MinPrice > request.MaxPrice)
            {
                return result;
            }

            var query = _dbContext.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(p => p.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                var description = request.Description.Trim();
                query = query.Where(p => p.Description.Contains(description));
            }

            if (request.ClassId.HasValue)
            {
                query = query.Where(p => p.ClassId == request.ClassId.Value);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= request.MaxPrice.Value);
            }

            if (request.HasPhoto.HasValue)
            {
                if (request.HasPhoto.Value)
                {
                    query = query.Where(p => p.Photo != null && p.Photo != "");
                }
                else
                {
                    query = query.Where(p => p.Photo == null || p.Photo == "");
                }
            }

            result.Value = await query
                .OrderBy(p => p.Name)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Photo = p.Photo,
                    Price = p.Price,
                    ClassId = p.ClassId,
                    ClassName = p.Class.Name
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return result;
        }
    }
}
