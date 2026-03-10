namespace SanMu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Topic_1();
            //Topic_2();
            Topic_4();
        }
        
        static void Topic_1()
        {
            int a, b;
            Console.WriteLine("请输入第一个数：");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("请输入第二个数：");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine(a > b ? a : b);
        }

        static void Topic_2()
        {
            Console.WriteLine("请输入姓名：");
            string name = Console.ReadLine();
            Console.WriteLine(name == "帅哥" ? "帅哥" : "美女");
        }

        static void Topic_4()
        {
            Console.WriteLine("请输入一个年份，我来判断是否是闰年");
            int leapYear = int.Parse(Console.ReadLine());
            Console.WriteLine( ((leapYear % 400 == 0) || ((leapYear % 4 == 0) && (leapYear % 100 != 0)))
                                                ? "leapYear" : "noleapYear");
        }
    }
}
