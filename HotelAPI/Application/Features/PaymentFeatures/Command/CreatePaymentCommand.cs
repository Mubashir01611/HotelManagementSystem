using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Payment;
using MediatR;

namespace Application.Features.PaymentFeatures.Command
{
    public class CreatePaymentCommand : IRequest<GetPaymentDto>
    {
        public CreatePaymentDto CreatePayment { get; }
        public CreatePaymentCommand(CreatePaymentDto createPaymentDto)
        {
            CreatePayment = createPaymentDto;
        }
        public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, GetPaymentDto>
        {
            private readonly IPaymentService _paymentService;

            public CreatePaymentCommandHandler(IPaymentService paymentService)
            {
                _paymentService = paymentService;
            }
            public async Task<GetPaymentDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
            {
                return await _paymentService.AddPayment(request.CreatePayment);
            }
        }
    }
    
    
}
