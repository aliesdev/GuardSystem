using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GS.Domain.Entities
{
    public class Package
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Sender { get; set; } = null!;
        public string Recipient { get; set; } = null!;
        public string Type { get; set; } = null!; // نامه، بسته پستی ...
        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
        public bool Collected { get; set; } = false;
        public DateTime? CollectedAt { get; set; }
    }
}
