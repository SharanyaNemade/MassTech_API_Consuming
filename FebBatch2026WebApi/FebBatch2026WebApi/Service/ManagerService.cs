using AutoMapper;
using FebBatch2026WebApi.Data;
using FebBatch2026WebApi.DTO;
using FebBatch2026WebApi.Models;
using FebBatch2026WebApi.Repo;

namespace FebBatch2026WebApi.Service
{
    public class ManagerService : IManagerService
    {
        ApplicationDbContext db;
        IMapper mapper;
        public ManagerService(ApplicationDbContext db,IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }
        public void AddManager(ManagerDTO mdto)
        {
            var m = new Manager()
            {
                mname=mdto.mname
            };
            db.managers.Add(m);
            db.SaveChanges();
        }

        public List<ManagerDTO> FetchAllManagers()
        {
            var data=db.managers.ToList();
            var res=mapper.Map<List<ManagerDTO>>(data);
            return res;
        }
    }
}
