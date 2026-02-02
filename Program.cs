using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.Tracing;
using System.IO;

namespace óraimunka_01._28
{
    class Program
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
            Dictionary<string, int> osztalyok = new Dictionary<string, int>();

            osztalyok["11f"] = 39;
            osztalyok["9c"] = 35;
            osztalyok["12c"] = 40;

            osztalyok["9c"]++;

            if (osztalyok.ContainsKey("9c"))
            {
                Console.WriteLine("9c:" + osztalyok["9c"] + " fő");
            }

            foreach (var item in osztalyok)
            {
                Console.WriteLine(item.Key);
                Console.WriteLine(item.Value + " fő");
            }
           
            //foreach (string osztalyNeve in osztalyok.Keys)
            //{
            //    Console.WriteLine(osztalyNeve);
            //    Console.WriteLine(osztalyok[osztalyNeve] + " fő");
            //}

            /*  Dictionary<string, int> fizetesiModok = new Dictionary<string, int>();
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
                  }*/
            //Saját megoldás
            Dictionary<string, int> valami = new Dictionary<string, int>();
            foreach (var item in sorok)
            {
                string fizetesi = item[6];
                if (valami.ContainsKey(fizetesi))
                {
                    valami[fizetesi]++;
                }
                else
                {
                    valami.Add(fizetesi, 1);
                }
            }
            //kiíratás
            foreach (var item in valami.Keys)
            {
                Console.WriteLine($"\t {item}: {valami[item]} fuvar");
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
                string[] eredmeny = new string[1];

                foreach (var item in sorok)
                {
                    if (Convert.ToInt32(item[2]) > leghosszabb)
                    {
                    leghosszabb = Convert.ToInt32(item[2]);
                        eredmeny=item;

                    }
                }
            Console.WriteLine($"fuvar hossza: {eredmeny[2]}");
            Console.WriteLine(eredmeny[0]);
            Console.WriteLine(eredmeny[3]);
            Console.WriteLine(eredmeny[4]);
            //8
            List<string[]> fileba = new List<string[]>();
            StreamWriter sw = new StreamWriter("hiba.txt");
            foreach (var item in sorok)
            {
                if (int.Parse( item[2])>0 && double.Parse(item[4])>0 && double.Parse(item[3])==0)
                {
                    //  Console.WriteLine($"időtartam: {item[2]}\tviteldíj: {item[4]}, míg a távolság: {item[3]}");
                    fileba.Add(item);
                }
            }
            //Linq rendezés
            var rendezett = fileba.OrderBy(x => x[1]).ToList();
            Console.WriteLine("rendezett"  );
            Console.WriteLine();
            foreach (var item in rendezett)
            {
               sw.WriteLine($"{item[0]}; {item[1]};{item[2]};{item[3]};{item[4]};{item[5]};{item[6]};");
            }
            sw.Close();
            Console.ReadLine();
        }
        }
    }


 
