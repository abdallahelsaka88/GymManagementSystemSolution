using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagemen.DAL.Models
{
    public class Booking : BaseEntity
    {
        public Member Member { get; set; }
        public int MemberId{ get; set; }
        public Session Session { get; set; }
        public int SessionId { get; set; }

        public bool IsAttented { get; set; }
    }
}
