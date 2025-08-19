using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session__06
{
    internal class PointX
    {
        public int X { get; set; }
        public PointX(int x)
        {
            X=x ;
        }
        public override string ToString()
        {
            return $"X: {X}";
        }
    }
}
