
using System.Runtime.InteropServices;
using System.Text.Unicode;

namespace _19._8_DesafioDictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Informe o caminho inteiro do arquivo: ");
            string path = Console.ReadLine();
            try
            {
                Dictionary<string, int> urnas = new Dictionary<string, int>();
                using (StreamReader sr = File.OpenText(path))
                {
                    while(!(sr.EndOfStream))
                    {
                        string[] line = sr.ReadLine().Split(',');
                        string candidato = line[0];
                        int votos = int.Parse(line[1]);

                        if (!urnas.ContainsKey(candidato))
                        {
                            urnas[candidato] = votos;
                        }
                        else
                        { 
                            urnas[candidato] += votos;
                        }
                    }
                }

                foreach (KeyValuePair<string, int> cand in urnas)
                {
                    Console.WriteLine(cand.Key+", "+cand.Value);
                }


            }
            catch (IOException ex)
            {
                Console.WriteLine("Ocorreu um erro: "+ex.ToString());
            }
        }

    }
}
