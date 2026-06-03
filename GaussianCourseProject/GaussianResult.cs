using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaussianCourseProject
{
    public class GaussianResult
    {
        public bool IsSuccess { get; set; }

        public string Status { get; set; }

        public double[] Answers { get; set; }

        public string Steps { get; set; }

        public GaussianResult()
        {
            IsSuccess = false;
            Status = "";
            Answers = new double[0];
            Steps = "";
        }
    }
}
