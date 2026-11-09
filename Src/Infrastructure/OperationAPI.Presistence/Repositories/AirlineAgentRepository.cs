using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Domain;
using OperationAPI.Presistence.Models;

namespace OperationAPI.Presistence.Repositories
{
    public class AirlineAgentRepository : GenericRepository<AirLineAgentDomain, AirLineAgent>, IAirlineAgentService
    {
        public AirlineAgentRepository(Entities context, IMapper mapper) : base(context, mapper)
        {
        }

       
        public async Task<AirLineAgentDomain> getByUserId(string userId)
        {
            var data = await this.Context.AirLineAgents.Include(q => q.AirLine).FirstOrDefaultAsync(q => q.UserId == userId);

            if (data != null)
            {
                return this.Mapper.Map<AirLineAgentDomain>(data);
            }

            return new AirLineAgentDomain();
        }

        public async Task<bool> IsUniqueObject(AirLineAgentDomain model)
        {
            return await Context.AirLineAgents.AnyAsync(x => x.Id != model.Id && x.NameAn == model.NameAn);
        }


        public async Task<List<AirLineAgentDomain>> GetAirLineAgentByAirlineId(int? AirlineId)
        {
            var data = await Context.AirLineAgents
                .Where(x => x.AirLineId == AirlineId)
                .ToListAsync();

            var result = Mapper.Map<List<AirLineAgentDomain>>(data);
            return result;
        }

        public async Task<List<ListDomain>> getList()
        {
            return await Context.AirLineAgents
                .Select(x => new ListDomain
                {
                    Id = x.Id,
                    Name = x.NameAn    /// ما محتا ج mapper 
                })
                .ToListAsync();
        }

        //public async Task<List<AirLineAgentViewDomain>> getAllAirlineAgent()
        //{
        //    var data = await Context.AirLineAgents
        //        .Include(x => x.AirLine) // <--- ضروري جداً لجلب بيانات شركة الطيران
        //        .AsNoTracking()          // (اختياري) لتحسين الأداء في استعلامات القراءة
        //        .ToListAsync();

        //    var result = Mapper.Map<List<AirLineAgentViewDomain>>(data);
        //    return result;
        //}

        public async Task<List<AirLineAgentViewDomain>> getAllAirlineAgent()
        {
            return await Context.AirLineAgents
                .ProjectTo<AirLineAgentViewDomain>(Mapper.ConfigurationProvider)
                .ToListAsync();
        }
    }
}
