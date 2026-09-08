namespace ClassTypesLab.PartialClassExample
{
    public partial class Person
    {
        public int GetAge()
        {
            int age = DateTime.Now.Year - BirthDate.Year;

            return age;
        }
        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
