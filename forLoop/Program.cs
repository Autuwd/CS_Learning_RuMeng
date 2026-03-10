namespace forLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Topic_2();
            //Topic_3();
            //Topic_4();
            Topic_6();
        }

        static void Topic_2()
        {
            int sum = 0;
            for (int i = 1; i < 101; i++)
            {
                
                if(i % 2 == 0)
                {
                    sum += i;
                    Console.WriteLine(i);
                }
            }
            Console.WriteLine("sum = " + sum);
        }

        static void Topic_3()
        {
            for (int daffodil = 100; daffodil < 1000; daffodil++) 
            {
                int a = daffodil / 100;
                int b = daffodil % 100 / 10;
                int c = daffodil % 10;
                if(daffodil == a*a*a +  b*b*b + c*c*c)
                {
                    Console.WriteLine(daffodil);
                }
            }
        }

        static void Topic_4()
        {
            for(int i = 1; i < 10;  i++)
            {
                for(int  j = 1; j < i+1; j++)
                {
                    Console.Write("{0} X {1} = {2}", j, i, i * j);
                    Console.Write("\t");
                }
                Console.Write("\n");

            }
        }

        static void Topic_6()
        {
            for( int i = 0; i < 10; i++)
            {
                for(int j = 0; j < i + 1; j++)
                {
                    Console.Write('*');
                }
                Console.WriteLine();
            }
        }
    }
}
