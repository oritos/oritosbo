using MenuBuilder;
namespace Fleet6
{

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            MissileTechnique torpedoTechnique = new(1.0);
            MissileTechnique balisticTechnique = new(0.5);
            MissileTechnique cruiseTechnique = new(0.2);

            Missile ori = new(torpedoTechnique);
            Missile noam = new(balisticTechnique);
            Missile itamar = new(cruiseTechnique);

            List<Missile> missiles = new();

            MissileLauncher kipatbarzel = new(missiles);

            kipatbarzel.AddMissile(ori);
            kipatbarzel.AddMissile(noam);
            kipatbarzel.AddMissile(itamar);

            Console.WriteLine(kipatbarzel.InventoryReport());
            kipatbarzel.Launch(torpedoTechnique, 1);
            Console.WriteLine(kipatbarzel.InventoryReport());

            Console.ReadLine();
        }
    }
}


