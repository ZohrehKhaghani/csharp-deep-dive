// See https://aka.ms/new-console-template for more information
using ClassTypesLab;
using ClassTypesLab.AbstractClassExample;
using ClassTypesLab.PartialClassExample;
using ClassTypesLab.SealedClassExample;
using ClassTypesLab.StaticClassExample;

//-------------- Abstract Class Example --------------//
Console.WriteLine($"Simple demo app to work with different types of classes. {Environment.NewLine}");
Console.WriteLine("----------------------------------------------");

Console.WriteLine($">_> Abstract class example: {Environment.NewLine}");
Shape rectangle = new Rectangle();
double rectangleArea = rectangle.Area();
Console.WriteLine($"Rectangle area: {rectangleArea} {Environment.NewLine}");
double rectanglePerimeter = rectangle.Perimeter();
Console.WriteLine($"Rectangle perimeter: {rectanglePerimeter} {Environment.NewLine}");

Shape circle = new Circle();
double circleArea = circle.Area();
Console.WriteLine($"Circle area: {circleArea} {Environment.NewLine}");
double circlePerimter = circle.Area();
Console.WriteLine($"Circle perimeter: {circlePerimter} {Environment.NewLine}");

rectangle.ChangeColor();

//-------------- Sealed Class Example --------------//
Console.WriteLine($"{Environment.NewLine}>_> Sealed class example: {Environment.NewLine}");

BankAccount bankAccount = new BankAccount(1000);
bankAccount.Deposit(30000);
Console.WriteLine($"Bank account balance is {bankAccount.Balance}");
if(bankAccount.IsRich())
    Console.WriteLine("This account is rich.");
else
    Console.WriteLine("This account is not rich.");

//-------------- Static Class Example --------------//
Console.WriteLine($"{Environment.NewLine}>_> Static class example: {Environment.NewLine}");

UserMessageHelper.GreetUser();
RequestData.GetADouble("Enter a double value:");

//this example shows we can share a static member value accross a type
//every time a new instance is created, the value of Total will be added by one
var first = new NonStaticClass();
var second = new NonStaticClass();
var third = new NonStaticClass();

Console.WriteLine($"Shared value accross a type: {NonStaticClass.Total}");

//-------------- Partial Class Example --------------//
Console.WriteLine($"{Environment.NewLine}>_> Partial class example: {Environment.NewLine}");

Person person = new()
{
    FirstName = "Talina",
    LastName = "Zuzu",
    BirthDate = new DateTime(1990, 10, 1)
};

Console.WriteLine($"This is {person.GetFullName()} and she is {person.GetAge()}.");