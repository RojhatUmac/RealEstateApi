using RealEstate.Domain.Interfaces;
using RealEstate.Domain.Entities;
using RealEstate.Application.Houses.Queries;

namespace RealEstate.Application.Houses.Handlers
{
    public class GetHouseByIdQueryHandler
    {
        private readonly IHouseRepository _houseRepository;

        public GetHouseByIdQueryHandler(IHouseRepository houseRepository)
        {
            _houseRepository = houseRepository;
        }

        public async Task<House?> Handle(GetHouseByIdQuery query)
        {
            return await _houseRepository.GetByIdAsync(query.Id);
        }
    }
}
