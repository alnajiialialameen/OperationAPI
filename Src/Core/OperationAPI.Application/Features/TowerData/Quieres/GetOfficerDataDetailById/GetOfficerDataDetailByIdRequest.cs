using MediatR;
using OperationAPI.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationAPI.Application.Features.TowerData.Quieres.GetOfficerDataDetailById
{
  
    public record GetOfficerDataDetailByIdRequest(int TowerDataId) : IRequest<OfficerDataDetailDomain>
    {

    }
}
