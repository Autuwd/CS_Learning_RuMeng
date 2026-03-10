namespace XianShiZhuanHuan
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
            //显示转换有
            //1.括号强转
            int d = (int)0.000001;
            Console.WriteLine(d);
            //2.Parse()
            int i = int.Parse("123");
            Console.WriteLine(i);
            //3.Convert.To~()
            char c = Convert.ToChar(i);
            Console.WriteLine(c);
            //4.ToString()
            d.ToString();
            Console.WriteLine(d);
        }

        static void Topic_2()
        {
            char c1 = (char)25069;
            Console.WriteLine(c1);
        }
    }
}
