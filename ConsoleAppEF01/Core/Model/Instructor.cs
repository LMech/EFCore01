using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_01.Core.Model
{
    public class Instructor
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }

        [MaxLength(255)]
        public string Address { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal HourRate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Bonus { get; set; }

        public int Dept_ID { get; set; }
    }

}
