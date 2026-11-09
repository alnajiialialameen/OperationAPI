using MediatR;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Domain;

namespace OperationAPI.Application.Features.TowerData.Quieres.GetOfficerDataDetailById
{
  
    class GetOfficerDataDetailByIdRequestHandler : IRequestHandler<GetOfficerDataDetailByIdRequest, OfficerDataDetailDomain>
    {
        private readonly ITowerDataService service;

        public GetOfficerDataDetailByIdRequestHandler(ITowerDataService service)
        {
            this.service = service;
        }

        public async Task<OfficerDataDetailDomain> Handle(GetOfficerDataDetailByIdRequest request, CancellationToken cancellationToken)
        {
            var data = await service.GetOfficerDataDetailById(request.TowerDataId);
            if (data == null)
            {
                // throw new Exception
                data = new OfficerDataDetailDomain();  //لو مافي يجب لي بيانات فاضية
            }

            return data;
        }
    }
}
