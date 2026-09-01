using System.Numerics;

namespace GenericsLab
{
    public class GenericMethod
    {
        //returns the default value of whatever T type is
        public static T GetDefaultValue<T>()
        {
            return default;
        }
        //Type inference: compiler will automatically determine type of T based of the method argument
        public static void PrintType<T>(T value)
        {
            Console.WriteLine($"Type of {value} is {typeof(T)}");
        }
        //T must be a class which has a parameterless constructor
        //else  "return new T()" will result in a compile error
        public static T CreateInstance<T>() where T : new()
        {
            return new T();
        }
        //T must be a number (with help of Generic Math)
        public static T AddNumbers<T>(T firstNumber, T secondNumber) where T : INumber<T>
        {
            return firstNumber + secondNumber;
        }
    }
}
