using System;
namespace MenuBuilder
{
    public class Option
    {
        public String Prompt { get; }
        public object? Value { get; private set; }
        public IValidate Validator { get; }
        public IAction Action { get; }

        public Option(String prompt, IValidate validator, IAction action)
        {
            this.Prompt = prompt;
            this.Validator = validator;
            this.Action = action;
        }

        public bool TrySetValue(object input, out String error)
        {
            if (!Validator.IsValid(input, out error))
                return false;

            Value = input;
            return true;
        }

        public void Execute()
        {
            Action.Execute();
        }
    }

}

