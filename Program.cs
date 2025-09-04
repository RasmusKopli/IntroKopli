namespace ConsoleKopli
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            int käimasolevAasta = 2025;
            int olenNiiVana = 560;
            int tehteTulemus = käimasolevAasta + olenNiiVana;

            //float pikkus = 2.5f;

            string sõnum = "Teie vanus on: ";

            //bool miskion = false;

            //Console.WriteLine(sõnum+tehteTulemus);
            */
            
            int arv1 = 0;
            int arv2 = 0;
            Console.WriteLine("Tere, palun sisesta esimene arv: ");
            arv1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Tere, palun sisesta teine arv: ");
            arv2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Missugust tehet soovid teha? + - / *");
            string tehtetüüp = Console.ReadLine();
            int tehe = 0;

            if (tehtetüüp == "+" /*tingimus siia*/)
            {
                tehe = arv1 + arv2;
            }
            if (tehtetüüp == "-")
            {
                tehe = arv1 - arv2;
            }
            if (tehtetüüp == "/")
            {
                tehe = arv1 / arv2;
            }
            if (tehtetüüp == "*")
            {
                tehe = arv1 * arv2;
            }

            Console.WriteLine($"{tehtetüüp} Tehte tulemus: {tehe}");

            /*
            int liitmine = liidetav1 + liidetav2;
            Console.WriteLine($"Tehte tulemus: {liitmine}");
            Console.WriteLine("Tehte tulemus: "+liitmine);
            */

            // + liitmine
            // - lahutamine
            // / jagamine
            // * korrutamine

            /*
            int lahutav1 = 0;
            int lahutav2 = 0;
            Console.WriteLine("Tere, palun sisesta esimene lahutav arv: ");
            lahutav1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Tere, palun sisesta teine lahutav arv: ");
            lahutav2 = int.Parse(Console.ReadLine());
            int lahutamine = lahutav1 - lahutav2;
            Console.WriteLine($"Tehte tulemus: {lahutamine}");
            Console.WriteLine("Tehte tulemus: "+lahutamine);

            int jagatav1 = 0;
            int jagatav2 = 0;
            Console.WriteLine("Tere, palun sisesta esimene jagatav arv: ");
            jagatav1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Tere, palun sisesta teine jagatav arv: ");
            jagatav2 = int.Parse(Console.ReadLine());
            int jagamine = jagatav1 / jagatav2;
            Console.WriteLine($"Tehte tulemus: {jagamine}");
            Console.WriteLine("Tethe tulemus: "+jagamine);

            int korrutav1 = 0;
            int korrutav2 = 0;
            Console.WriteLine("Tere, palun sisesta esimene korrutav arv: ");
            korrutav1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Tere, palun sisesta teine korrutav arv: ");
            korrutav2 = int.Parse(Console.ReadLine());
            int korrutamine = korrutav1 * korrutav2;
            Console.WriteLine($"Tehte tulemus:  {korrutamine}");
            Console.WriteLine("Tehte tulemus: " + korrutamine);
            */

        }
    }
}
