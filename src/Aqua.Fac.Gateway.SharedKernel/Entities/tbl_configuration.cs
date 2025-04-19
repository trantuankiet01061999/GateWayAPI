using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqua.Fac.Gateway.SharedKernel.Entities
{
    public class tbl_configuration
    {
        [Key]
        public int Index { get; set; }
        public int? previous_day { get; set; }
        public string? time_pos { get; set; }
        public string? event_type { get; set; }
        public string? proceed_affter_event { get; set; }
        public DateTime? time_last_sync { get; set; }
    }
}
