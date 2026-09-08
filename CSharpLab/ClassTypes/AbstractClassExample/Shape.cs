namespace ClassTypesLab.AbstractClassExample
{
    public abstract class Shape
    {
        public Shape() 
        {
            Console.WriteLine("I am a shape");
        }

        public abstract double Area();
        public abstract double Perimeter();
        public void ChangeColor()
        {
            Console.WriteLine("Enter the name of the color you want: ");
            string newColor = Console.ReadLine();
            Console.WriteLine($"The shape color is now {newColor}");
        }
        public void GetShapeLocation()
        {
            Console.WriteLine("This shape is located in X and Y");
        }
    }
}
