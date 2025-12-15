using System;
namespace MenuBuilder
{
	public class CompositeAction:IAction
	{
        private readonly List<IAction> _actions;
        public CompositeAction(List<IAction> actions)
		{
			_actions = actions;	
		}
		public void Execute()
		{
			foreach(IAction action in _actions)
			{
				action.Execute();
			}
		}
	}
}

