namespace ClassTypesLab.AbstractClassExample
{
    public class Circle : Shape
    {
        public Circle() 
        {
            Console.WriteLine("My name is Circle.");
        }
        public override double Area()
        {
            Console.WriteLine("To calculate the area of a circle, please enter the radius:");
            string radius = Console.ReadLine();
            double area = Math.Pow(double.Parse(radius), 2) * Math.PI;

            return area;
        }

        public override double Perimeter()
        {
            Console.WriteLine("To calculate the area of a circle, please enter the radius:");
            string radius = Console.ReadLine();
            double perimeter = double.Parse(radius) * 2 * Math.PI;

            return perimeter;
        }
    }
}
