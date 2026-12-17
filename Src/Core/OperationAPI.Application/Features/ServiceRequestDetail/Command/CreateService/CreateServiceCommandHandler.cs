using AutoMapper;
using MediatR;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Application.Exceptions;
using OperationAPI.Domain;
namespace OperationAPI.Application.Features.ServiceRequestDetail.Command.CreatelService
{
    
    public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, ServiceRequestDetailmodel>
    {

        readonly IServiceRequestDetailService service;

        public CreateServiceCommandHandler(IServiceRequestDetailService service)
        {
            this.service = service;
          
        }
        public async Task<ServiceRequestDetailmodel> Handle(CreateServiceCommand command, CancellationToken cancellationToken)
        {
            var validator = new CreateServiceCommandValidator(service);
            var validationResult = await validator.ValidateAsync(command);
            if (validationResult.Errors.Any())
            {

                throw new BadRequestException(nameof(ServiceRequestDetailmodel), validationResult.Errors);
            }

            var obj = await service.CreatelService(command.model);
            return obj;
        }

    }




















}
