namespace StringAdd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Topic_1();
            //Topic_2();
            
            
            bool gameOver, startGame; //是可以不初始化
            int a = 10, b = 15;
            // 10 > 10 false
            gameOver = a > (b - 5); //false
            // false == false
            startGame = gameOver == (b > (a + 5));// true
            Console.WriteLine("startGame = " + startGame);


        }

        static void Topic_1()
        {
            Console.WriteLine("请输入用户姓名：");
            string user = Console.ReadLine();
            Console.WriteLine("你好，{0}",user);
        }

        static void Topic_2()
        {
            Console.WriteLine("请输入用户姓名：");
            string user = Console.ReadLine();
            Console.WriteLine("请输入用户年龄：");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("{0} {1}岁了",user,age);
        }
    }
}
