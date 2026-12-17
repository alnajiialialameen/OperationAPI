
using FluentValidation;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Domain;

namespace OperationAPI.Application.Features.ServiceRequestDetail.Command.CreatelService
{
  

    public class CreateServiceCommandValidator : AbstractValidator<CreateServiceCommand>
    {
        private readonly IServiceRequestDetailService service;

        public CreateServiceCommandValidator(IServiceRequestDetailService service)
        {
            RuleFor(q => q.model.TowerDataId)
                .NotEmpty().WithMessage("TowerDataId Is Required");

            RuleFor(q => q.model.ServiceTypeId)
               .NotEmpty().WithMessage("ServiceTypeId Is Required");

            //RuleFor(q => q.model.ServiceTypeId)
            // .NotEmpty().WithMessage("ServiceTypeId Is Required");

            RuleFor(q => q.model)
                .MustAsync(IsUniqueObject)
                .WithMessage("Object Already Exist");

            this.service = service;
        }

        private async Task<bool> IsUniqueObject(ServiceRequestDetailmodel model, CancellationToken token)
        {
            return !await service.IsUniqueObject(model);
        }
    }
}
