using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;
using RealEstate.Application.Houses.Commands;

namespace RealEstate.Application.Houses.Handlers
{
    public class UpdateHouseCommandHandler
    {
        private readonly IHouseRepository _houseRepository;

        public UpdateHouseCommandHandler(IHouseRepository houseRepository)
        {
            _houseRepository = houseRepository;
        }

        public async Task<House?> Handle(UpdateHouseCommand command)
        {
            // 1. Ev var mı kontrol et
            var house = await _houseRepository.GetByIdAsync(command.Id);
            if (house == null)
                return null;

            // 2. Alanları güncelle
            house.Title = command.Title;
            house.Description = command.Description;
            house.City = command.City;
            house.District = command.District;
            house.Neighborhood = command.Neighborhood;
            house.FullAddress = command.FullAddress;
            house.RoomCount = command.RoomCount;
            house.SquareMeter = command.SquareMeter;
            house.BuildingAge = command.BuildingAge;

            // 3. Repository üzerinden güncelle
            await _houseRepository.UpdateAsync(house);

            return house;
        }
    }
}
