using Microsoft.AspNetCore.Components.Endpoints;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Task7.Entities
{
    public class Component
    {
        [Required]
        [StringLength(10)]
        public string Code { get; set; }
        [Required]
        [MaxLength(300)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Required]
        public int ComponentManufacturersId { get; set; }
        public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
        [Required]
        public int ComponentTypeId { get; set; }
        public ComponentType ComponentType { get; set; } = null!;
        public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();


    }
}
