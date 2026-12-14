using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class ListOrderLinesQuery : IRequest<OperationResult<PagedResult<OrderLineDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtused: ühe tellimuse / ühe toote read
        public int? OrderId { get; set; }
        public int? ProductId { get; set; }

        // Otsing toote nime järgi
        public string ProductName { get; set; }

        // Vahemik: kogus
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }

        // Vahemik: ühiku hind
        public decimal? MinUnitPrice { get; set; }
        public decimal? MaxUnitPrice { get; set; }

        // Vahemik: rea summa (Quantity * UnitPrice)
        public decimal? MinLineTotal { get; set; }
        public decimal? MaxLineTotal { get; set; }
    }
}
