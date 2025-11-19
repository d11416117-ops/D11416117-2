namespace D11416117_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool contimeLoop = false;

            do
            {
                Console.WriteLine("輸入true繼續迴圈 ; 輸入false中斷迴圈");
                contimeLoop = Convert.ToBoolean(Console.ReadLine());

            } while (contimeLoop);
        }
    }
}
