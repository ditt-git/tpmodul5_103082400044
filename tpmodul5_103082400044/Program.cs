namespace tp5
{
    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
        }
    }
    class Program
    {
        static void Main(String[] args)
        {
            DataGeneric<string> NIM = new DataGeneric<string>("103082400044");
            NIM.PrintData();
        }
    }
}
