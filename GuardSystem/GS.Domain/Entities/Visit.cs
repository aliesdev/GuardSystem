using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GS.Domain.Entities
{
    public class Visit
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid GuestId { get; set; }
        public Guest Guest { get; set; } = null!;


        public string HostName { get; set; } = null!; // ملاقات شونده
        public string HostUnit { get; set; } = null!;


        public DateTime ScheduledTime { get; set; }
        public DateTime? CheckInAt { get; set; }
        public DateTime? CheckOutAt { get; set; }


        public string? IdDocument { get; set; } // نوع مدرک
        public string? CompanionDetails { get; set; }
        public string? Notes { get; set; }
        public bool CardIssued { get; set; } = false;
    }
}
