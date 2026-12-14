using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers
{
    public class ListCustomersQuery : IRequest<OperationResult<PagedResult<CustomerDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsing nime VÕI e-posti järgi (üks väli mõlema jaoks)
        public string Search { get; set; }

        // Täpsemad tekstifiltrid
        public string Name { get; set; }
        public string Email { get; set; }

        // Vahemik: klientide tellimuste arv
        public int? MinOrderCount { get; set; }
        public int? MaxOrderCount { get; set; }

        // Erijuhtum: true = ainult kliendid, kellel on tellimusi,
        // false = ainult kliendid, kellel tellimusi pole
        public bool? HasOrders { get; set; }
    }
}
