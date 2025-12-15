using System;
namespace MenuBuilder
{
	public interface IMenuPresenter
	{
		object GetInput(string option);
		void ShowMessage(string message);
		void ShowErrorMessage(string errorMessage);
	}
}

