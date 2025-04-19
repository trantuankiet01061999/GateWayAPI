using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aqua.Fac.Gateway.SharedKernel.Entities
{
    public class TA_TimeLog
    {
        [Key]
        [Column(Order = 0)]
        [MaxLength(30)]
        public required string EmployeeATID { get; set; }

        [MaxLength(50)]
        public required string EmployeeCode { get; set; }

        [Column(Order = 2)]
        public DateTime Time { get; set; }

        [Key]
        [Column(Order = 1)]
        public int CompanyIndex { get; set; }

        public int? WorkCode { get; set; }

        [Key]
        [Column(Order = 3)]
        [MaxLength(20)]
        public string? MachineSerial { get; set; }

        public short InOutMode { get; set; }

        public short SpecifiedMode { get; set; }

        [MaxLength(5)]
        public string? Action { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? UpdatedUser { get; set; }

        public long? EventIndex { get; set; }

        public bool? Suggest { get; set; }
    }
}
