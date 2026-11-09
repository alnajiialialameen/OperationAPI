using MediatR;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Application.Features.ServiceDetailList.CreateServiceDetailList;
using OperationAPI.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationAPI.Application.Features.ServiceDetailList.UpdateServiceDetailList
{
 


    public class UpdateServiceDetailListCommandHandler : IRequestHandler<UpdateServiceDetailListCommand, ServiceRequestDetailDomain>
    {

        readonly IServiceRequestDetailService service;

        public UpdateServiceDetailListCommandHandler(IServiceRequestDetailService service)
        {
            this.service = service;

        }
        public async Task<ServiceRequestDetailDomain> Handle(UpdateServiceDetailListCommand command, CancellationToken cancellationToken)
        {
            //var validator = new CreateDepartureServiceValidator(service);
            //var validationResult = await validator.ValidateAsync(command);
            //if (validationResult.Errors.Any())
            //{

            //    throw new BadRequestException(nameof(DepartureInitialDomain), validationResult.Errors);
            //}

            var obj = await service.UpdateServiceDetailList(command.TowerDataId, command.model);
            return obj;
        }

    }

}
