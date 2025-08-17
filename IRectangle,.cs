using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02__OOP04
{
    internal class IRectangle_ : IShape
    {
        private double x; private double y; 
        public double Area { get ; set  ; }

        public IRectangle_(double _x, double _y)
        {
            x= _x;
            y= _y;
        }
        public double GetArea()
        {
            Area = x * y;
            return Area;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Area for Rectangle = {Area}");
        }
    }
}
