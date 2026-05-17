using System.ComponentModel.DataAnnotations;

namespace Task7.Entities
{
    public class ComponentManufacturer
    {

        public int Id { get; set; }
        [Required]
        [MaxLength(30)]
        public string Abbreviation { get; set; } = string.Empty;
        [Required]
        [MaxLength(300)]
        public string FullName { get; set; } = string.Empty;
        public DateTime FoundationDate { get; set; }

    }
}
