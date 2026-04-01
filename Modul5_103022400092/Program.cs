namespace Modul5_103022400092
{

    public class PemrosesData
    {
        public void DapatkanNilaiTerbesar<T>(T a, T b, T c)
        {
            dynamic a1 = a;
            dynamic b1 = b;
            dynamic c1 = c;

            if (a1 > b1 && a1 > c1)
            {
                Console.WriteLine(a1);
            }
            else if (b1 > a1 && b1 > c1)
            {
                Console.WriteLine(b1);
            }
            else if (c1 > a1 && c1 > b1)
            {
                Console.WriteLine(c1);
            }
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            PemrosesData data = new PemrosesData();
            data.DapatkanNilaiTerbesar<float>(24.2f, 33.4f, 61.6f);
        }
    }
}
