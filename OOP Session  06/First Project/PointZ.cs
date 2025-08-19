using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session__06
{
    internal class PointZ: PointY,ICloneable
    {
        public int Z { get; set; }
        public PointZ(int x, int y,int z) : base(x,y)
        {
            Z = z;
        }
        public override string ToString()
        {
            return $"X: {X}, Y: {Y}, Z: {Z}";
        }

        public object Clone()
        {
            return new PointZ(this.X, this.Y, this.Z);
        }
    }
}
