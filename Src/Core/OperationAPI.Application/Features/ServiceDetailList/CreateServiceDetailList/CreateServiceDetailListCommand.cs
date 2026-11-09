using MediatR;
using OperationAPI.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationAPI.Application.Features.ServiceDetailList.CreateServiceDetailList
{

    public class CreateServiceDetailListCommand : IRequest<ServiceRequestDetailDomain>
    {
        public int TowerDataId { get; set; }
        public List<ServiceRequestDetailmodelDomain> model { get; set; }

        public CreateServiceDetailListCommand(int towerDataId, List<ServiceRequestDetailmodelDomain> model)
        {
            this.TowerDataId = towerDataId;
            this.model = model;
        }
    }
}
