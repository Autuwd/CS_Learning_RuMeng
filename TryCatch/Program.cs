namespace TryCatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Topic_1();
            Topic_2();
        }

        static void Topic_1()
        {
            try
            {
                
                Console.WriteLine("请输入一个数字：");
                long lo = long.Parse(Console.ReadLine());
                Console.WriteLine(lo);
            }
            catch 
            {
                Console.WriteLine("输入错误");
            }
        }

        static void Topic_2()
        {
            try
            {
                Console.WriteLine("请输入语文、数学、英语成绩：");
                int i = 0;
                int[] a = new int[3];
                while (i < 3)
                {
                    a[i] = int.Parse(Console.ReadLine());
                    i++;
                }
                int j = 0;
                while (j < 3)
                {
                    Console.WriteLine(a[j]);
                    j++;
                }


            }
            catch
            {
                Console.WriteLine("输入错误");
            }
        }
    }
}
