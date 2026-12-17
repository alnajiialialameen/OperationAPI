using MediatR;
using OperationAPI.Domain;

namespace OperationAPI.Application.Features.ServiceRequestDetail.Command.CreatelService
{
   
    public class CreateServiceCommand : IRequest<ServiceRequestDetailmodel>
    {
        public CreateServiceCommand(ServiceRequestDetailmodel model)
        {
            this.model = model;
        }
        public ServiceRequestDetailmodel model { get; set; }
    }
}
