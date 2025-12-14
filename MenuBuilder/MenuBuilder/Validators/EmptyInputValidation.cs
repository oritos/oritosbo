using System;
namespace MenuBuilder
{
	public class EmptyInputValidation:IValidate
	{
		public EmptyInputValidation()
		{
		}
		public bool IsValid(Object input, out String error)
		{
			input.ToString();
			if (input.Equals(String.Empty))
			{
				error = "Empty Input";
				return false;
			}
			error = String.Empty;
			return true;
		}
	}
}

