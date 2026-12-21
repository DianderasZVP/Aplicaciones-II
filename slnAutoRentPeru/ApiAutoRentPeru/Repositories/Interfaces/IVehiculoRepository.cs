using ApiAutoRentPeru.Models;

namespace ApiAutoRentPeru.Repositories.Interfaces
{
    public interface IVehiculoRepository
    {
        Task<List<Vehiculo>> GetAll();
        Task<Vehiculo?> GetById(int id);
        Task<Vehiculo> Create(Vehiculo vehiculo);
        Task<bool> Update(Vehiculo vehiculo);
        Task<bool> Delete(int id);
    }
}
