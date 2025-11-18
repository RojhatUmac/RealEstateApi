using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Infrastructure.Context;
using RealEstate.Domain.Entities;
using System.Security.Claims;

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
            return Ok(houses);
        }

        // POST: api/house
        [HttpPost]
        public async Task<IActionResult> Create(HouseDto dto)
        {
            // JWT'den userId al (AuthService'de NameIdentifier olarak ekli)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Token geçersiz veya userId bulunamadı.");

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
            return Ok(house);
        }
    }
}
