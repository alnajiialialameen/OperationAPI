using OperationAPI.Domain;

namespace OperationAPI.Application.Contracts.Services
{
   public interface IServiceRequestDetailService :IGenericService<ServiceRequestDetailDomain>
    {
        Task<ServiceRequestDetailmodel> CreatelService(ServiceRequestDetailmodel model); 

        Task<ServiceRequestDetailmodel> UpdateService(ServiceRequestDetailmodel model);
        Task<bool> IsUniqueObject(ServiceRequestDetailmodel model);
        Task<List<ServiceRequestDetailViewDomain>> GetIServiceRequestDetailServiceByTowerId(int? TowerId);


        Task<ServiceRequestDetailDomain> ConfirmAgent(confirmServiceDetailDomain model);
        Task<ServiceRequestDetailDomain> AcceptOfficer(confirmServiceDetailDomain model);


        Task<ServiceRequestDetailDomain> CreatelServiceDetailList(int TowerDataId, List<ServiceRequestDetailmodelDomain> model);
        Task<ServiceRequestDetailDomain> UpdateServiceDetailList(int TowerDataId, List<ServiceRequestDetailmodelDomain> model);

        Task<List<ServiceRequestDetailDomain>> GetIServiceDetail(int? TowerId);
       


    }
}
