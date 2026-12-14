using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Classes
{
    public class ListClassesQueryHandler : IRequestHandler<ListClassesQuery, OperationResult<PagedResult<ClassDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListClassesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<ClassDto>>> Handle(ListClassesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ClassDto>>();
            result.Value = PagedResult<ClassDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemusi ei saa kunagi olla -> ei pöördu andmebaasi poole
            if (request.MaxProductCount < 0)
            {
                return result;
            }

            if (request.MinProductCount > request.MaxProductCount)
            {
                return result;
            }

            if (request.HasProducts == false && request.MinProductCount > 0)
            {
                // Kategoorias ei tohi olla tooteid, aga neid peaks olema vähemalt 1
                return result;
            }

            if (request.HasProducts == true && request.MaxProductCount == 0)
            {
                // Kategoorias peab olema tooteid, aga lubatud on maksimaalselt 0
                return result;
            }

            var query = _dbContext.Classes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(c => c.Name.Contains(name));
            }

            if (request.MinProductCount.HasValue)
            {
                var min = request.MinProductCount.Value;
                query = query.Where(c => _dbContext.Products.Count(p => p.ClassId == c.Id) >= min);
            }

            if (request.MaxProductCount.HasValue)
            {
                var max = request.MaxProductCount.Value;
                query = query.Where(c => _dbContext.Products.Count(p => p.ClassId == c.Id) <= max);
            }

            if (request.HasProducts.HasValue)
            {
                if (request.HasProducts.Value)
                {
                    query = query.Where(c => _dbContext.Products.Any(p => p.ClassId == c.Id));
                }
                else
                {
                    query = query.Where(c => !_dbContext.Products.Any(p => p.ClassId == c.Id));
                }
            }

            result.Value = await query
                .OrderBy(c => c.Name)
                .Select(c => new ClassDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductCount = _dbContext.Products.Count(p => p.ClassId == c.Id)
                })
                .GetPagedAsync(request.Page, request.PageSize, cancellationToken);

            return result;
        }
    }
}
