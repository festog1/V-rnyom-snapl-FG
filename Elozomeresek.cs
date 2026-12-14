using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VérnyomásnaplóFG
{

    internal class Elozomeresek
    {
        public string time { get; set; }
        public string day { get; set; }
        public string sis { get; set; }
        public string dis { get; set; }
        public string pulse { get; set; }
        public string meds { get; set; }

        public Elozomeresek(string read)
        {

            string[]darabok = read.Split(';');
            darabok[0] = time;
            darabok[1] = day;
            darabok[2] = sis;
            darabok[3] = dis;
            darabok[4] = pulse;
            darabok[5] = meds;
        }
    }
}
