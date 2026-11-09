using MediatR;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Application.Features.ServiceRequestDetail.Command.CreatelService;
using OperationAPI.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationAPI.Application.Features.ServiceDetailList.CreateServiceDetailList
{
  

    public class CreateServiceDetailListCommandHandler : IRequestHandler<CreateServiceDetailListCommand, ServiceRequestDetailDomain>
    {

        readonly IServiceRequestDetailService service;

        public CreateServiceDetailListCommandHandler(IServiceRequestDetailService service)
        {
            this.service = service;

        }
        public async Task<ServiceRequestDetailDomain> Handle(CreateServiceDetailListCommand command, CancellationToken cancellationToken)
        {
            //var validator = new CreateDepartureServiceValidator(service);
            //var validationResult = await validator.ValidateAsync(command);
            //if (validationResult.Errors.Any())
            //{

            //    throw new BadRequestException(nameof(DepartureInitialDomain), validationResult.Errors);
            //}

            var obj = await service.CreatelServiceDetailList(command.TowerDataId, command.model);
            return obj;
        }

    }



}
