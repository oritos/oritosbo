using System;
namespace Fleet6
{
	public class MissileTechnique
	{
        private readonly double _baseRate;

        public MissileTechnique(double baseRate)
        {
            _baseRate = baseRate;
        }

        public bool IsReadyToDeploy()
        {
            double possibilites = 1 + (1 / _baseRate);
            Random rnd = new();
            return (rnd.Next(1, (int)possibilites) == 1);
        }
    }
}

