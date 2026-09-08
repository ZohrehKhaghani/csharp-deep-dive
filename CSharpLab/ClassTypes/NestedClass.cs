namespace ClassTypesLab
{
    public class NestedClass
    {
        //Nested class usage is when the outer class needs a type for its own context
        //which is part of its implementation
        //nested class has no access to the instance of its outer class
        //it usually used for encapsulation: this type is part of my implementation and I don't want to expose it
        //although nested class can be Public but it lies inside the outer class scope, this is a matter of contcept
        public class ClassInsideClass
        {

        }
    }
}
