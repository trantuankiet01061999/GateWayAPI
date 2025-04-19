using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace Aqua.Fac.Gateway.SharedKernel.Entities
{
    public class tbl_user_info
    {
        [Key]
        public int id { get; set; }
        public string? user_code { get; set; }
        public string? user_name { get; set; }
        public string? plant { get; set; }
        public string? position { get; set; }
        public string? department_code { get; set; }
        public string? department_name { get; set; }
        public string? is_active { get; set; }
        public DateTime? departure_time { get; set; }
        public DateTime? entry_time { get; set; }
        public DateTime created_date { get; set; }
    }
}
