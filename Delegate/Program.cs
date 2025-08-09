using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate
{
    class Calculate
    {
        internal int add(int x, int y)
        {
            return x + y;
        }
    }
    internal delegate int CalculateDelegate(int x, int y);
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculate cal = new Calculate();
            CalculateDelegate calculateDelegate = new CalculateDelegate(cal.add);
            int result = calculateDelegate(10, 20);
            Console.WriteLine("Result of addition: " + result);
        }
    }
}
