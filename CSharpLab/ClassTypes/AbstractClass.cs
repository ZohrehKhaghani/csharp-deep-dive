namespace ClassTypesLab
{
    //used as a template for other classes
    //or when we want to share logic between classes or force them to implement a behavior
    //abstract class cannot be instanciated but they can have constructors
    //those constructors are executed when an instance of a concrete derived class is created
    public abstract class AbstractClass
    {
        public AbstractClass()
        {
            Console.WriteLine("instance of an abstract class");
        }
        //cannot have implementation
        //child class MUST override it
        public abstract void AbstractMethod();

        //child class CANNOT override it
        public void MethodWithImpl()
        {
            Console.Write("I am a method with implementation inside abstract class");
        }

        //child class CAN override it
        public virtual void VirtualMethod()
        {
            Console.Write("I am a virtual method with implementation inside an abstract class");
        }
    }
}