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
            time  = darabok[0];
            day = darabok[1];
            sis = darabok[2];
            dis = darabok[3];
            pulse = darabok[4];
            meds = darabok[5];
        }
    }
}
