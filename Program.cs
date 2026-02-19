namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Notebook notebook = new Notebook("Lenovo", 1, 1400, 16, 512);
            notebook.Sale();
            notebook.ShowFullData();
        }
    }
}
