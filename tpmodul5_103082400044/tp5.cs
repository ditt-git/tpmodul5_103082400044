namespace tp5
{
    public class HaloGeneric<T>
    {
        private T printNama;

        public void SapaUser(T nama)
        {
            printNama = nama;
        }

        public T print()
        {
            return printNama;
        }
    }
    class Program
    {
        static void Main(String[] args)
        {

            HaloGeneric<string> nama = new HaloGeneric<string>();
            nama.SapaUser("Pradipta Firdaus Eka Nugraha");
            Console.WriteLine("Nama Kamu : " + nama.print());

        }
    }
}

