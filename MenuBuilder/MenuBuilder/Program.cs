using System;
namespace MenuBuilder
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello World");

            EmptyInputValidation emptyString = new();
            DoNothing nothing = new();

            PrintInput print = new();
            Option cyberAcademyWelcome = new Option("Please enter your name", emptyString, nothing);
            //Option cyberAcademyLastName = new Option("Please enter your last name", emptyString, print);

            List<Option> cyberAcademyOptions = new();
            cyberAcademyOptions.Add(cyberAcademyWelcome);
            //cyberAcademyOptions.Add(cyberAcademyLastName);
            LinearMenu cyberAcademyMenu = new(cyberAcademyOptions);

            ConsoleMenuPresenter cyberAcademyPresenter = new();

            MenuController cyberAdademyMenuController = new(cyberAcademyMenu, cyberAcademyPresenter);

            cyberAdademyMenuController.Run();
            //Console.WriteLine(cyberAcademyMenu.GetAllValues().Values.ToList()[0]);
            //Console.Read();
        }
        
    }
}
