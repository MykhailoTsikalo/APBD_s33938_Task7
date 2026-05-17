using System.ComponentModel.DataAnnotations;

namespace Task7.Entities
{
    public class Pc
    {
        [Required]
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null;
        [Required]
        public float Weight { get; set; }
        [Required]
        public int Warranty { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        [Required]
        public int Stock { get; set; }

        public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();
    }
}
