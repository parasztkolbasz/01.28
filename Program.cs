using System.Diagnostics.Tracing;

namespace _01._28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string[]> sorok = new List<string[]>();
            StreamReader sr = new StreamReader("fuvar.csv");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string[] sor = sr.ReadLine().Split(';');
                sorok.Add(sor);
                //lista.Add(sr.ReadLine().Split(';'));
            }
            sr.Close();


            //3.
            Console.WriteLine($"3. feladat: {sorok.Count} fuvar");

            //4.
            double bevetel = 0;
            int fuvarokSzama = 0;
            foreach (string[] mezok in sorok)
            {
                if (mezok[0] == "6185")
                {
                    bevetel += Convert.ToDouble(mezok[4]) + Convert.ToDouble(mezok[5]);
                    fuvarokSzama++;
                }
            }
            Console.WriteLine($"{bevetel}-volt a bevetele, ami {fuvarokSzama}-nyi fuvarbol jott ossze");

            //5.
            //Dictionary<string, int> osztalyok = new Dictionary<string, int>();

            //osztalyok["11F"] = 39;
            //osztalyok["9C"] = 35;
            //osztalyok["12C"] = 40;

            //osztalyok["9C"]++;

            //if (osztalyok.ContainsKey("9C"))
            //{
            //    Console.WriteLine("9C:" + osztalyok["9C"] + " fő");
            //}

            //foreach (KeyValuePair<string, int> item in osztalyok)
            //{
            //    Console.WriteLine(item.Key);
            //    Console.WriteLine(item.Value+" fő");
            //}

            //foreach (string osztalyNeve in osztalyok.Keys)
            //{
            //    Console.WriteLine(osztalyNeve);
            //    Console.WriteLine(osztalyok[osztalyNeve] + " fő");
            //}

            Dictionary<string, int> fizetesiModok = new Dictionary<string, int>();
            foreach (string[] mezok in sorok)
            {
                string fizetesiMod = mezok[6];
                if (!fizetesiModok.ContainsKey(fizetesiMod))  //Egy új fizetési mód jött szembe
                {
                    //fizetesiModok[fizetesiMod] = 1;
                    fizetesiModok.Add(fizetesiMod, 1);
                }
                else
                {
                    fizetesiModok[fizetesiMod] += 1;
                }
            }

            foreach (string fizetesiMod in fizetesiModok.Keys)
            {
                Console.WriteLine($"\t{fizetesiMod}: {fizetesiModok[fizetesiMod]} fuvar");
            }



            //6.
            double osszes = 0;
            foreach (var item in sorok)
            {
                osszes += osszes + (Convert.ToDouble(item[3]) * 1.6);
            }
            Console.WriteLine($"{Math.Round(osszes, 2)}");

            //7.
            int leghosszabb = 0;
            List<string> strings = new List<string>();
            foreach (var item in sorok)
            {
                if (Convert.ToInt32(item[2]) > leghosszabb)
                {
                    strings.Add(item[0]);

                }
            }
        }
    }
}

