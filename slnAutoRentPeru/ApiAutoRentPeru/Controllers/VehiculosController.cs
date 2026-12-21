using ApiAutoRentPeru.Models;
using ApiAutoRentPeru.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiAutoRentPeru.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculosController : ControllerBase
    {
        private readonly IVehiculoRepository _repository;

        public VehiculosController(IVehiculoRepository repository)
        {
            _repository = repository;
        }

        // GET: api/vehiculos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repository.GetAll());
        }

        // GET: api/vehiculos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var vehiculo = await _repository.GetById(id);
            if (vehiculo == null) return NotFound("Vehículo no encontrado.");
            return Ok(vehiculo);
        }

        // POST: api/vehiculos
        [HttpPost]
        public async Task<IActionResult> Create(Vehiculo vehiculo)
        {
            if (vehiculo.PrecioAlquilerDia <= 0)
                return BadRequest("El precio por día debe ser mayor que 0.");

            var nuevo = await _repository.Create(vehiculo);
            return CreatedAtAction(nameof(GetById), new { id = nuevo.IdVehiculo }, nuevo);
        }

        // PUT: api/vehiculos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Vehiculo vehiculo)
        {
            if (id != vehiculo.IdVehiculo)
                return BadRequest("El id no coincide.");
            if (vehiculo.PrecioAlquilerDia <= 0)
                return BadRequest("El precio por día debe ser mayor que 0.");

            if (!await _repository.Update(vehiculo)) return NotFound("Vehículo no encontrado.");
            return NoContent();
        }

        // DELETE: api/vehiculos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _repository.Delete(id)) return NotFound("Vehículo no encontrado.");
            return NoContent();
        }
    }
}
