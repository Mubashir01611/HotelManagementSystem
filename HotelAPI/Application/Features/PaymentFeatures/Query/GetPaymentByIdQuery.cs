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
    public class GetPaymentByIdQuery : IRequest<GetPaymentDto>
    {
        public int Id { get; }
        public GetPaymentByIdQuery(int id)
        {
            Id = id;
        }

        public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, GetPaymentDto>
        {
            private readonly IPaymentService _paymentService;
            public GetPaymentByIdQueryHandler(IPaymentService paymentService)
            {
                _paymentService = paymentService;
            }
            public async Task<GetPaymentDto> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
            {
                return await _paymentService.GetPaymentById(request.Id);
            }
        }

    }
}
