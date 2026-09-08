namespace ClassTypesLab.StaticClassExample
{
    public static class UserMessageHelper
    {
        private static string AppName { get; set; }

        static UserMessageHelper()
        {
            AppName = "C# Lab";
        }

        public static void GreetUser()
        {
            int hourOfDay = DateTime.Now.Hour;
            if(hourOfDay < 12)
            {
                Console.WriteLine("Good morning!");
            }
            else if(hourOfDay < 19)
            {
                Console.WriteLine("Good afternoon!");
            }
            else
            {
                Console.WriteLine("Good evening!");
            }

            Console.WriteLine($"Welcome to {AppName}");
        }
    }
}
