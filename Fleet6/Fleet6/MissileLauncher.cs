using System;
using System.Reflection;

namespace Fleet6
{
	public class MissileLauncher
	{
        public List<Missile> inventory;

		public MissileLauncher(List<Missile>inputInventory)
		{
			inventory = inputInventory;
		}

        public string InventoryReport()
        {
            String report = "location | launch status | technique";
            for (int i = 0; i < inventory.Count; i++)
            {
                report += $"\n    {i}, \t   {inventory[i].launchStatus}, {inventory[i].technique}";
            }
            return report;
        }

        public void AddMissile(Missile aMissile)
		{
			inventory.Add(aMissile);
		}

        public void Disarm(int index)
        {
            inventory.Remove(inventory[index]);
        }
        public void Disarm()
        {
            for (int index = 0; index < inventory.Count; index++)
            {
                Disarm(index);
            }
        }

        public void Launch(MissileTechnique technique, int amount)
        {
            int destination = 0;
            for (int index = 0; index < inventory.Count; index++)
            {
                if (destination == amount) { break; }
                if (inventory[index].launchStatus == LaunchStatusOptions.readyToDeploy && inventory[index].technique == technique)
                {
                    destination++;
                    if (inventory[index].technique.IsReadyToDeploy())
                    {
                        Console.WriteLine("Boom");
                        this.Disarm(index);
                    }
                    else { inventory[index].launchStatus = LaunchStatusOptions.failed; }
                }
            }
        }
        public void Launch(String totalWar)
        {
            if(totalWar == "TotalWar")
            {
                for (int index = 0; index < inventory.Count; index++)
                {
                    if (inventory[index].technique.IsReadyToDeploy())
                    {
                        Console.WriteLine("Boom");
                        this.Disarm(index);
                    }
                    else { inventory[index].launchStatus = LaunchStatusOptions.failed; }
                }
            }
            else
            {
                Console.WriteLine("Invalid input, only allowed string is TotalWar");
            }
            
        }
	}
}

