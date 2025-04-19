using Aqua.Fac.Gateway.SharedKernel.Common;
using System.ComponentModel.DataAnnotations;

namespace Aqua.Fac.Gateway.SharedKernel.Entities
{
    public class tbl_user_attendance
    {
        [Key]
        public required string user_attendance_id { get; set; }
        public required string user_code { get; set; }
        public DateTime face_time { get; set; }
        public string? gate_id { get; set; }
        public string? remark { get; set; }
        public bool status { get; set; }
        public DateTime? synctime1 { get; set; }
        public DateTime? synctime2 { get; set; }
        public DateTime? synctime3 { get; set; }
        public DateTime? synctime4 { get; set; }
        public DateTime? synctime5 { get; set; }
        public string? sync_reference_id { get; set; }
    }
}