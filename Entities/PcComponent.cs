using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Task7.Entities
{
    public class PcComponent
    {

        public int PcId { get; set; }
        public Pc Pc { get; set; }
        public string ComponentCode { get; set; } = string.Empty;
        public Component Component { get; set; }
        public int Amount { get; set; }
    }
}
