using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Payment;
using MediatR;

namespace Application.Features.PaymentFeatures.Query
{
    public class GetAllPaymentsQuery : IRequest<IEnumerable<GetPaymentDto>>
    {
       public class GetAllPaymentsQueryHandler : IRequestHandler<GetAllPaymentsQuery, IEnumerable<GetPaymentDto>>
        {
            private readonly IPaymentService _paymentService;
            public GetAllPaymentsQueryHandler(IPaymentService paymentService)
            {
                _paymentService = paymentService;
            }
            public async Task<IEnumerable<GetPaymentDto>> Handle(GetAllPaymentsQuery request, CancellationToken cancellationToken)
            {
                return await _paymentService.GetAllPayments();
            }
        }
    }
}
