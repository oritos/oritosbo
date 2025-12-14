using System;
namespace MenuBuilder
{
    public class LinearMenu : Menu
    {
        private int _currentIndex = 0;

        public LinearMenu(List<Option> options): base(options){}

        public override bool IsFinished
        {
            get
            {
                return _currentIndex >= options.Count;
            }
        }

        public override Option CurrentOption
        {
            get
            {
                return options[_currentIndex];
            }
        }

        public override void Advance()
        {
            _currentIndex++;
        }

        public Dictionary<string, object?> GetAllValues()
        {
            var result = new Dictionary<string, object?>();
            foreach (var option in options)
            {
                result[option.Prompt] = option.Value;
            }
            return result;
        }

    }

}

