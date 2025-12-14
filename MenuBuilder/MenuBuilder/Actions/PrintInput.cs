using System;
namespace MenuBuilder
{
	public class PrintInput: IAction
	{ 
		public PrintInput(){}

		public void Execute()
			{
				String? input = Console.ReadLine();
				Console.WriteLine(input);

			}
	}
}

