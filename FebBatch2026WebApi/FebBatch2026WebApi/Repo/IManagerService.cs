using FebBatch2026WebApi.DTO;
using FebBatch2026WebApi.Models;

namespace FebBatch2026WebApi.Repo
{
    public interface IManagerService
    {
        void AddManager(ManagerDTO m);

        List<ManagerDTO> FetchAllManagers();
    }
}
