using System;
namespace MenuBuilder
{
	public interface IValidate
	{
		bool IsValid(object input, out string errorMessage);
	}
}

