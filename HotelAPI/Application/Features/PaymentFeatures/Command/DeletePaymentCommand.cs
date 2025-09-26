using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.PaymentFeatures.Command
{
    public class DeletePaymentCommand : IRequest<Unit>
    {
        public int Id { get; }
        public DeletePaymentCommand(int id)
        {
            Id = id;
        }

        public class DeletePaymentCommandHandler : IRequestHandler<DeletePaymentCommand, Unit>
        {
            private readonly IPaymentService _paymentService;
            public DeletePaymentCommandHandler(IPaymentService paymentService)
            {
                _paymentService = paymentService;
            }
            public async Task<Unit> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
            {
                await _paymentService.DeletePayment(request.Id);
                return Unit.Value;
            }
        }

    }
}
