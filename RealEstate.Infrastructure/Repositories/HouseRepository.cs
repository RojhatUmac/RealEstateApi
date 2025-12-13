using Microsoft.EntityFrameworkCore;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;
using RealEstate.Infrastructure.Context;

namespace RealEstate.Infrastructure.Repositories
{
    public class HouseRepository : IHouseRepository
    {
        private readonly AppDbContext _context;

        public HouseRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<House> GetByIdAsync(int id)
        {
            var house = await _context.Houses.FirstOrDefaultAsync(h => h.Id == id);
            if (house != null)            
                return house;            
            else            
                return null;            
        }
        public async Task<House> UpdateAsync(House house)
        {
            _context.Houses.Update(house);
            await _context.SaveChangesAsync();
            return house;
        }
    }
}
