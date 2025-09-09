using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_01.Core.Model
{
    public class CourseInst
    {

        public int inst_ID { get; set; }
        public int Course_ID { get; set; }

        [MaxLength(255)]
        public string evaluate { get; set; }
    }

}
