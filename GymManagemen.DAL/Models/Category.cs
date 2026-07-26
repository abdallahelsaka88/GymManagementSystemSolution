using GymManagemen.DAL.Configrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagemen.DAL.Models
{
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; }
        public ICollection<Session> Sessions { get; set; }
    }
}
