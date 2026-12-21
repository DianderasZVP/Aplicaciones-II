using ApiAutoRentPeru.Data;
using ApiAutoRentPeru.Models;
using ApiAutoRentPeru.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiAutoRentPeru.Repositories
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly DataContext _context;

        public VehiculoRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Vehiculo>> GetAll()
        {
            return await _context.Vehiculos.ToListAsync();
        }

        public async Task<Vehiculo?> GetById(int id)
        {
            return await _context.Vehiculos.FindAsync(id);
        }

        public async Task<Vehiculo> Create(Vehiculo vehiculo)
        {
            _context.Vehiculos.Add(vehiculo);
            await _context.SaveChangesAsync();
            return vehiculo;
        }

        public async Task<bool> Update(Vehiculo vehiculo)
        {
            var existente = await _context.Vehiculos.FindAsync(vehiculo.IdVehiculo);
            if (existente == null) return false;

            existente.Marca = vehiculo.Marca;
            existente.Modelo = vehiculo.Modelo;
            existente.Año = vehiculo.Año;
            existente.Placa = vehiculo.Placa;
            existente.PrecioAlquilerDia = vehiculo.PrecioAlquilerDia;
            existente.Disponible = vehiculo.Disponible;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var existente = await _context.Vehiculos.FindAsync(id);
            if (existente == null) return false;

            _context.Vehiculos.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
