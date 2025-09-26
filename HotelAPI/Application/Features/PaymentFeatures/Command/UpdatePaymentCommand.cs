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
    public class UpdatePaymentCommand : IRequest<GetPaymentDto>
    {
        public UpdatePaymentDto UpdatePayment { get; }
        public int Id { get; }

        public UpdatePaymentCommand(UpdatePaymentDto updatePaymentDto, int id)
        {
            UpdatePayment = updatePaymentDto;
            Id = id;
        }

        public class UpdatePaymentCommandHandler : IRequestHandler<UpdatePaymentCommand, GetPaymentDto>
        {
            private readonly IPaymentService _paymentService;
            public UpdatePaymentCommandHandler(IPaymentService paymentService)
            {
                _paymentService = paymentService;
            }
            public async Task<GetPaymentDto> Handle(UpdatePaymentCommand request, CancellationToken cancellationToken)
            {
                return await _paymentService.UpdatePayment(request.Id,request.UpdatePayment);
            }
        }

    }
}
