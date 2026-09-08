namespace ClassTypesLab
{
    //static class is generally used where we don't want to instanciate a class to use its members
    //often used for helper classes or utilities    
    public static class StaticClass
    {
        public static int _value = 10;

        //static classes are not stateless
        ///AppName can be a state, cause it holds the current state of this object 
        //even if its value never change during runtime
        public static string AppName { get; set; }

        //will result in compile error: static class can't have instance member
        //public int _anotherValue = 10;

        //static class can have static constructor
        //but it is parameterless, has no access modifier
        //only runs once in runtime to initialize static members (before first access to type initialization)
        static StaticClass()
        {
            AppName = "My App";
        }
        
        public static void StaticMethod()
        {

        }

        //will result in compile error: static class can't have instance member
        //public void NonStaticMethod()
        //{

        //}
    }
    public class NonStaticClass
    {
        //this static member will be shared across this "type"
        public static int Total = 0;

        public int _value = 10;
        public NonStaticClass()
        {
            //Total value will be changed everytime a new instance of this class initialized
            Total++;
        }

        public static void StaticMethod()
        {
            //will result in compile error, cause _value is an instance member
            //so an object-reference is required in order to access _value
            //therefore we can't use an instance memebr inside a static method

            //Console.WriteLine(_value);
        }
    }
}
