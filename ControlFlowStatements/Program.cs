// Control Flow Statements - CÓDIGO CORREGIDO
using System;

namespace ControlFlowStatements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Llamar a los métodos de ejemplo
            ifStatementExample();
            switchStatementExample();
        }

        private static void ifStatementExample()
        {
            int number = 10;

            if (number > 5)
            {
                Console.WriteLine("El numero es mayor que 5"); +
            }
            else
            {
                Console.WriteLine("El numero es 5 o menor");
            }
        }

        private static void switchStatementExample() 
        {
            int day = 3;
            string dayName;

            switch (day)
            {
                case 1:
                    dayName = "Monday";
                    break; 
                case 2:
                    dayName = "Tuesday";
                    break; 
                case 3:
                    dayName = "Wednesday"; 
                    break; 
                case 4:
                    dayName = "Thursday";
                    break; 
                case 5:
                    dayName = "Friday";
                    break; 
                case 6:
                    dayName = "Saturday";
                    break; 
                case 7:
                    dayName = "Sunday";
                    break; 
                default:
                    dayName = "Invalid day"; 
                    break; 
            }

            
            Console.WriteLine($"Day {day} is: {dayName}");
        }
    }
}