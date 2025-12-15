using System;
namespace Fleet6
{
    public enum LaunchStatusOptions
    {
        readyToDeploy,
        failed
    }

    public class Missile
	{
		public MissileTechnique technique;
		public LaunchStatusOptions launchStatus;

		public Missile(MissileTechnique tech, LaunchStatusOptions status = LaunchStatusOptions.readyToDeploy)
		{
			technique = tech;
			launchStatus = status;
		}
	}
}

