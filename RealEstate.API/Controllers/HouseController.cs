using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Houses.Commands;
using RealEstate.Application.Houses.Handlers;
using RealEstate.Application.Houses.Queries;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Context;
using System.Security.Claims;
using Application.Common.Models;

namespace RealEstate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Tüm endpoint'ler JWT ile korumalı
    public class HouseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HouseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/house
        [HttpGet]
        public IActionResult GetAll()
        {
            var houses = _context.Houses.ToList();
            return Ok(ApiResponse<object>.SuccessResponse(houses,"All advertisements brought"));
        }

        // GET: api/house/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromServices] GetHouseByIdQueryHandler handler)
        {
            var query = new GetHouseByIdQuery(id);
            var house = await handler.Handle(query);

            if (house == null)
                return NotFound(ApiResponse<string>.FailResponse("Ad not found"));

            return Ok(ApiResponse<object>.SuccessResponse(house,"announcement was made"));
        }

        // POST: api/house
        [HttpPost]
        public async Task<IActionResult> Create(HouseDto dto)
        {
            // JWT'den userId al (AuthService'de NameIdentifier olarak ekli)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized(ApiResponse<string>.FailResponse("The token is invalid or the user ID is incorrect.."));

            int userId = int.Parse(userIdClaim.Value);

            var house = new House
            {
                Title = dto.Title,
                Description = dto.Description,
                City = dto.City,
                District = dto.District,
                Neighborhood = dto.Neighborhood,
                FullAddress = dto.FullAddress,
                RoomCount = dto.RoomCount,
                SquareMeter = dto.SquareMeter,
                BuildingAge = dto.BuildingAge,
                CreatedUserId = userId,
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Houses.Add(house);
            await _context.SaveChangesAsync();
            return Ok(ApiResponse<object>.SuccessResponse(house, "The ad was created successfully."));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateHouseCommand command, [FromServices] UpdateHouseCommandHandler handler)
        {
            command.Id = id;
            var updatedHouse = await handler.Handle(command);

            if (updatedHouse == null)
                return NotFound(ApiResponse<string>.FailResponse("Ad not found"));

            return Ok(ApiResponse<object>.SuccessResponse(updatedHouse, "Ad updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromServices] DeleteHouseCommandHandler handler)
        {
            var command = new DeleteHouseCommand { Id = id };
            var result = await handler.Handle(command);

            if (!result)
                return NotFound(ApiResponse<string>.FailResponse("There is no such ad"));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Ad successfully deleted"));
        }
    }
}
