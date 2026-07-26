using GymManagemen.DAL.Configrations;
using GymManagemen.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagemen.DAL.Models
{
    public class Trainer : GymUser
    {
        public TrainerSpecialicty Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; }
    }
}
