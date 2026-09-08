namespace ClassTypesLab.AbstractClassExample
{
    public class Rectangle : Shape
    {        
        public Rectangle()
        {
            Console.WriteLine("My name is Rectangle.");
        }
        public override double Area()
        {
            Console.WriteLine("To calculate the area of a rectangle, please enter the length:");
            string length = Console.ReadLine();
            Console.WriteLine("enter the width: ");
            string width = Console.ReadLine();

            double area = double.Parse(length) * double.Parse(width);

            return area;
        }

        public override double Perimeter()
        {
            Console.WriteLine("To calculate the perimeter of a rectangle, please enter the length:");
            string length = Console.ReadLine();
            Console.WriteLine("Enter the width: ");
            string width = Console.ReadLine();

            double perimeter = (double.Parse(length) + double.Parse(width)) * 2;

            return perimeter;
        }
    }
}
