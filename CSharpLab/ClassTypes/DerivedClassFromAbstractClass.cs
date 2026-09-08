namespace ClassTypesLab
{
    public class DerivedClassFromAbstractClass : AbstractClass
    {
        //when a derived class is instanciated, it first calls the base class's constructor 
        //then the derived class's constructor will be executed
        //whether we use :base() or not (only if bas class has a parameterless accessible constructor)
        public DerivedClassFromAbstractClass() : base() 
        {
            //some more
        }
        //it IS mandatory to implement this method here
        //not implementing this method will result in compile error
        public override void AbstractMethod()
        {
            Console.WriteLine("I am an overridden method inside a child class");
        }

        //it's NOT mandatory to implement this method here (methods which are marked as virtual in parent class)
        public override void VirtualMethod()
        {
            base.VirtualMethod();
            Console.WriteLine("I am an overridden virtual method inside a child class");
        }
    }
}
