using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Interfaces
{
    public interface IHouseRepository
    {
        Task<House?> GetByIdAsync(int id);
        Task<House> UpdateAsync(House house);
        
    }
}
