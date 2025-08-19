using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session__06.Second_Project
{
    internal static class Maths
    {
       
        public static int Add(int number1, int number2)
        {
            return number1 + number2;
        }
        public static int Subtract(int number1, int number2)
        {
            return number1 - number2;
        }
        public static int Multiply(int number1, int number2)
        {
            return number1 * number2;
        }
        public static int Divide(int number1, int number2)
        {
            if (number2 == 0)
            {
                Console.WriteLine("Cannot divide by zero"); 
            }

            return number1 / number2;
        }
    }
    }
