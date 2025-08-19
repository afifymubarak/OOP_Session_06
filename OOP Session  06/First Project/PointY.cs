using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session__06
{
    internal class PointY: PointX ,IComparable<PointY>
    {
        public int Y { get; set; }
        public PointY(int x,int y):base(x)
        {
            Y = y;
        }
        public override string ToString()
        {
            return $"X: {X}, Y: {Y}";
        }

        public int CompareTo(PointY? other)
        {
            if (other == null) return 1; 
            else if(this.Y > other.Y)
                return 1;
            else if (this.Y < other.Y)
                return -1;
            else
                return 0; 
        }
    }
}
