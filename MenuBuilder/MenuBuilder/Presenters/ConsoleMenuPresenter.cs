using System;
namespace MenuBuilder
{
    using System;

    public class ConsoleMenuPresenter : IMenuPresenter
    {
        public object GetInput(string prompt)
        {
            Console.WriteLine($"{prompt}:");
            return Console.ReadLine();
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void ShowErrorMessage(string errorMessage)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(errorMessage);
            Console.ResetColor();
        }
    }

}

