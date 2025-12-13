using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;
using RealEstate.Application.Houses.Commands;

namespace RealEstate.Application.Houses.Handlers
{
    public class DeleteHouseCommandHandler
    {
        private readonly IHouseRepository _houseRepository;

        public DeleteHouseCommandHandler(IHouseRepository houseRepository)
        {
            _houseRepository = houseRepository;
        }

        public async Task<bool> Handle(DeleteHouseCommand command)
        {
            var house = await _houseRepository.GetByIdAsync(command.Id);

            if (house == null)
                return false;

            house.IsDeleted = true;

            await _houseRepository.UpdateAsync(house);

            return true;
        }
    }
}
