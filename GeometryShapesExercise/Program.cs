using System.Security.Principal;

namespace GeometryShapesExercise;

class Program
{
    static void Main(string[] args)
    {
        getInput();
    }

    public static void getInput()
    {
        char?  answer = null;
        
        while (answer != 'q')
        {
            
            Console.WriteLine("\nWhat kind of shape would you like to calculate");
            Console.WriteLine("==============================================");
            Console.Write("(c)ircle, (t)riangle, (r)ectanle, (s)quare, or (q)uit: ");
            answer = Convert.ToChar(Console.ReadLine());
            
            switch (answer)
            {
                case 'c':

                    // obtain radius from user
                    Console.WriteLine($"What is circle radius?");
                    double radius = Convert.ToDouble(Console.ReadLine());

                    // calculate circle area
                    Console.WriteLine($"Circular area = {calcCircleArea(radius)}");

                    break;
                
                case 't':
                    
                    // obtain base and height for triangle from user
                    Console.WriteLine("Please enter base of triangle");
                    double b = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Please enter height of triangle");
                    double h = Convert.ToDouble(Console.ReadLine());

                    // calculate triangle area
                    Console.WriteLine($"Triangle area = {calcTriangleArea(b, h)}");
                    break;
                
                case 'r':
                    
                    // get length and width from user
                    Console.WriteLine($"Please enter length of rectangle");
                    double l = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Please enter width of rectangle");
                    double w = Convert.ToDouble(Console.ReadLine());
                    
                    // calculate rectangle area and print to screen
                    Console.WriteLine($"Rectangle area = {calcRectangleArea(l,w)}");
                    break;
                
                case 's':
                    
                    // get length of sides from user
                    Console.WriteLine($"Please enter side of square");
                    double side = Convert.ToDouble(Console.ReadLine());
                    
                    // calculate square area
                    Console.WriteLine($"Square area = {calcSquareArea(side)}");
                    break;
                
                default:
                    break;
            }
        }

    }

    public static double calcCircleArea(double r)
    {
        return Math.PI * r * r;
    }
    
    public static double calcTriangleArea(double b, double h)
    {
        return b / 2 * h;
    }

    public static double calcRectangleArea(double length, double width)
    {
        return length * width;
    }
    
    public static double calcSquareArea(double side) {
        return side * side;
    }
}