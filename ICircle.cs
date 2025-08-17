using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02__OOP04
{
    internal class ICircle : IShape
    {
        private double x;
        public double Area { get ; set ; }

        public ICircle(double _x)
        {
            x = _x;
        }
        public double getArea()
        {
            Area = x*x*3.14 ;
            return Area ; 
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Area for circle = {Area}" ); 
        }
    }
}
