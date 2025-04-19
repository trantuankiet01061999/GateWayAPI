using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqua.Fac.Gateway.SharedKernel.Entities.cosmo
{
    public class base_face_machine_info
    {
        public long Id { get; set; }
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public DateTime? FaceTime { get; set; }
        public string? UpAddress { get; set; }
        public DateTime? CreateTime { get; set; }
        public string? Active { get; set; }
        public string? SiteCode { get; set; }
        public string? GateId { get; set; }
    }
}
