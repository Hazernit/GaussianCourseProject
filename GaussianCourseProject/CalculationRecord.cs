using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GaussianCourseProject
{
    public class CalculationRecord
    {
        public int Id { get; set; }

        public int Size { get; set; }

        public string MatrixText { get; set; }

        public string ResultText { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public CalculationRecord()
        {
            MatrixText = "";
            ResultText = "";
            Status = "";
            CreatedAt = DateTime.Now;
        }
    }
}
