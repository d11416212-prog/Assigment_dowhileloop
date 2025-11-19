namespace Assigment_dowhileloop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continueLoop = false;

            do
            {
                Console.WriteLine("輸入true繼續迴圈;輸入false中斷迴圈");
                continueLoop = Convert.ToBoolean(Console.ReadLine());
            } while (continueLoop);
        }
    }
}
