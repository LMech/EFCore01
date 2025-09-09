using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_01.Core.Model
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string FName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LName { get; set; }

        [MaxLength(255)]
        public string Address { get; set; }
        public int Age { get; set; }
        public int Dep_Id { get; set; }
    }
}
