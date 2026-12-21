using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ApiAutoRentPeru.Models
{
    public class Vehiculo
    {
        [Key]
        public int IdVehiculo { get; set; }

        [Required]
        public string Marca { get; set; } = string.Empty;

        [Required]
        public string Modelo { get; set; } = string.Empty;

        [Range(1900, 2026)]
        public int Año { get; set; }

        [Required]
        public string Placa { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal PrecioAlquilerDia { get; set; }

        public bool Disponible { get; set; } = true;
    }
}
