using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQuery : IRequest<OperationResult<PagedResult<OrderDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtused
        public int? CustomerId { get; set; }
        public string Status { get; set; }

        // Otsing kliendi nime järgi
        public string CustomerName { get; set; }

        // Vahemik: tellimuse kuupäev (OrderDateTo on kaasa arvatud, st kogu see päev)
        public DateTime? OrderDateFrom { get; set; }
        public DateTime? OrderDateTo { get; set; }

        // Vahemik: tellimuse kogusumma
        public decimal? MinTotal { get; set; }
        public decimal? MaxTotal { get; set; }

        // Erijuhtum: true = tellimusel on ridu, false = tühi tellimus (ridu pole)
        public bool? HasLines { get; set; }
    }
}
