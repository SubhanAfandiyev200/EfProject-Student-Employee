using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFProject.Models
{
    internal class Employee : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}
