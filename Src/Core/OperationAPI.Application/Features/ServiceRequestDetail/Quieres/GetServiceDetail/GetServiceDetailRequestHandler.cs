using MediatR;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Domain;
namespace OperationAPI.Application.Features.ServiceRequestDetail.Quieres.GetServiceDetail
{
   

    public class GetServiceDetailRequestHandler : IRequestHandler<GetServiceDetailRequest, List<ServiceRequestDetailDomain>>
    {
        private readonly IServiceRequestDetailService service;


        public GetServiceDetailRequestHandler(IServiceRequestDetailService service)
        {
            this.service = service;
        }


        public async Task<List<ServiceRequestDetailDomain>> Handle(GetServiceDetailRequest request, CancellationToken cancellationToken)
        {
            // 1. جلب البيانات المحلية
            var localData = await service.GetIServiceDetail(request.TowerId);



            return localData;
        }



    }

}
