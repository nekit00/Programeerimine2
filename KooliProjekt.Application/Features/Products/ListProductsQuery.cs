using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Products
{
    public class ListProductsQuery : IRequest<OperationResult<PagedResult<ProductDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsing nime ja kirjelduse järgi
        public string Name { get; set; }
        public string Description { get; set; }

        // Fikseeritud väärtus: konkreetne kategooria
        public int? ClassId { get; set; }

        // Vahemik: hind
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Erijuhtum: true = tootel on pilt, false = tootel pilti pole
        public bool? HasPhoto { get; set; }
    }
}
