using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Classes
{
    public class ListClassesQuery : IRequest<OperationResult<PagedResult<ClassDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsing nime järgi
        public string Name { get; set; }

        // Vahemik: mitu toodet kategoorias on
        public int? MinProductCount { get; set; }
        public int? MaxProductCount { get; set; }

        // Erijuhtum: true = kategooriad, kus on tooteid; false = tühjad kategooriad
        public bool? HasProducts { get; set; }
    }
}
