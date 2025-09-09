using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_01.Core.Model
{
    public class StudCourse
    {
        public int stud_ID { get; set; }
        public int Course_ID { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal Grade { get; set; }
    }
}
