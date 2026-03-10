namespace SuanShuYunSuanFu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Topic_1();
            //Topic_2();
            Topic_7();
        }

        static void Topic_1()
        {
            int age = 0;
            Console.WriteLine("请输入你的年龄：");
            age = int.Parse(Console.ReadLine());
            age += 10;
            Console.WriteLine("十年后你的年龄为：" + age);
        }

        static void Topic_2()
        {
            try
            {
                Console.WriteLine("请输入要计算圆的半径");
                int radius = int.Parse(Console.ReadLine());
                int areaV = radius * radius;
                int perimeterV = radius * 2;
                Console.WriteLine("周长为：" + perimeterV + "pai");
                Console.WriteLine("面积为：" + areaV + "pai");

            }
            catch
            {
                Console.WriteLine("半径输入错误");
            }
        }

        static void Topic_7()
        {
            int s = 987652;
            int d = s / (3600 * 24);
            int h = s % (3600 * 24) / 3600;
            int m = s % 3600 / 60;
            int s1 = s % 60;
            Console.WriteLine("d: " + d + "h: " + h + "m: " + m + "s" + s1);
        }
    }
}
