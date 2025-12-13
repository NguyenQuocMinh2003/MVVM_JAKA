using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_Jaka.Core
{
    public static class RobotSession
    {
        public static int Rshd;
        public static bool Connected { get; set; }
        public static bool PowerOn { get; set; }
        public static bool Enabled { get; set; }

        // state đọc từ SDK
        public static double[] JointPos = new double[6];
        public static double[] TCP = new double[6];
    }
}
