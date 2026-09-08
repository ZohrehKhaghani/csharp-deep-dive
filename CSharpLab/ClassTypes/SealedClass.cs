namespace ClassTypesLab
{
    //sealed classes are for when we don't want any other class inherit from them
    //so no class can override any bahavior of this class by inheritance 
    //but we can add new features to this class by using extension methods
    //this is a design decision, not a mechanism to prevent adding new behavior to a class
    public sealed class SealedClass
    {
        //sealed class is like a normal class
        //can have both static and instance members

        private string _value;
        public SealedClass()
        {
            _value = "none";
        }
        public SealedClass(string value)
        {
            _value = value;
        }

        public static void StaticMethod()
        {

        }
        public void InstanceMethod()
        {

        }
    }
}
