// See https://aka.ms/new-console-template for more information
using GenericsLab;

Console.WriteLine($"This is a simple Generics lab {Environment.NewLine}----------------------------");

//A generic method to print the type of the method argument
Console.WriteLine($"{Environment.NewLine}>_> Example of a generic method:");
GenericMethod.PrintType(10);        //compiler infers T as int
GenericMethod.PrintType("test");    //compiler infers T as string

//A generic method with "default" keyword
Console.WriteLine($"{Environment.NewLine}>_> Example of a generic method with default:");
Console.WriteLine($"Default value of type {typeof(int)} is {GenericMethod.GetDefaultValue<int>()}");
Console.WriteLine($"Default value of type {typeof(DateTime)} is {GenericMethod.GetDefaultValue<DateTime>()}");
Console.WriteLine($"Default value of type {typeof(bool)} is {GenericMethod.GetDefaultValue<bool>()}");

//A generic calss
Console.WriteLine($"{Environment.NewLine}>_> Example of a generic class:");
GenericCollection<int> intCollection = new GenericCollection<int>();
intCollection.Add(100);
intCollection.Add(150);
intCollection.Add(170);

Console.WriteLine($"First item of the int collection is: {intCollection.Get(0)}");

GenericCollection<string> stringCollection = new GenericCollection<string>();
stringCollection.Add("Hello");
stringCollection.Add("World");
stringCollection.Add("!");

Console.WriteLine($"First item of the string collection is: {stringCollection.Get(0)}");

//Generic methods with constraint
Console.WriteLine($"{Environment.NewLine}>_> Examples of generic methods with constraint:");
//T must be a class which has a paramererless constrcctor
Console.WriteLine($">_>> T must be a class which has a paramererless constrcctor:");
Person person = GenericMethod.CreateInstance<Person>();
Console.WriteLine($"Person name is: {person.Name}");

//T must be a number
Console.WriteLine($"{Environment.NewLine}>_>> T must be a number:");
Console.WriteLine($"The result of adding 10 and 13 is {GenericMethod.AddNumbers(10, 13)}.");
Console.WriteLine($"The result of adding 5.4 and 12.7 is {GenericMethod.AddNumbers(5.4, 12.7)}.");