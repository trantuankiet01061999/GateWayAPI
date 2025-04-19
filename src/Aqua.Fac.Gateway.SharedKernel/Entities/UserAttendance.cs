using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Aqua.Fac.Gateway.SharedKernel.Entities
{
    public class UserAttendance
    {
        public required string UserAttendanceId { get; set; }
        public required string UserCode { get; set; }
        public DateTime FaceTime { get; set; }
        public string? GateId { get; set; }
        public string? Remark { get; set; }
        public string? Status { get; set; }
        public string? UserName { get; set; }
        public string? Plant { get; set; }
        public string? Position { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public string? UserIsActive { get; set; }
        public DateTime? DepartureTime { get; set; }
        public DateTime? EntryTime { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
