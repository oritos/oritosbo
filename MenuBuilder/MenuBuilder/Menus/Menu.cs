using System;
using Microsoft.VisualBasic.FileIO;

namespace MenuBuilder
{
	public abstract class Menu
	{
		protected List<Option> options;

		protected Menu(List<Option> options)
        {
            this.options = options;
        }

        public abstract Option CurrentOption { get; }
        public abstract bool IsFinished { get; }
		public abstract void Advance();
	
	}
}

