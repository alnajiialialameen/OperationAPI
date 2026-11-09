using MediatR;
using OperationAPI.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationAPI.Application.Features.ServiceDetailList.UpdateServiceDetailList
{
  

    public class UpdateServiceDetailListCommand : IRequest<ServiceRequestDetailDomain>
    {
        public int TowerDataId { get; set; }
        public List<ServiceRequestDetailmodelDomain> model { get; set; }

        public UpdateServiceDetailListCommand(int towerDataId, List<ServiceRequestDetailmodelDomain> model)
        {
            this.TowerDataId = towerDataId;
            this.model = model;
        }
    }


}
