using System;
namespace MenuBuilder
{
    public class MenuController
    {
        private readonly Menu _menu;
        private readonly IMenuPresenter _presenter;

        public MenuController(Menu menu, IMenuPresenter presenter)
        {
            _menu = menu;
            _presenter = presenter;
        }

        public void Run()
        {
            while (!_menu.IsFinished)
            {
                var option = _menu.CurrentOption;

                // Get input from user via the presenter
                object input = _presenter.GetInput(option.Prompt);

                // Validate the input
                if (option.TrySetValue(input, out string error))
                {
                    // Execute the action(s) associated with the option
                    option.Execute();

                    // Move to the next option
                    _menu.Advance();
                }
                else
                {
                    // Show validation error
                    _presenter.ShowErrorMessage(error);
                }
            }

            // Menu specific results can be accessed directly from the menu class
            // for ex. if using LinearMenu: var results = ((LinearMenu)_menu).GetAllValues();
        }
    }

}

