using MediatR;
using OperationAPI.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationAPI.Application.Features.ServiceRequestDetail.Quieres.GetServiceDetail
{

    public record GetServiceDetailRequest(int? TowerId) : IRequest<List<ServiceRequestDetailDomain>>;
    
}
