using Api_Capas.Models;
using Api_Capas.Models.DTOs;
using Api_Capas.Repositories;
using Api_Capas.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Capas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductoseController : ControllerBase
    {
        private readonly ProductoService _service;
        public ProductoseController(ProductoService service) 
            => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductoCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }
       
    }
}
