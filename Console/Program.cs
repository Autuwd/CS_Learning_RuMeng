namespace ConsoleControl
{
    internal class Program
    {
        static int x = Console.WindowWidth / 2;
        static int y = Console.WindowHeight / 2 + 1;
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Red;
            
            while (true)
            {
                controlBlock();
                Console.Clear();
                Console.SetCursorPosition(x, y - 1);
                Console.Write("@");
            }
            
            
        }

        static void controlBlock()
        {
            char getKey = Console.ReadKey(true).KeyChar;

                switch (getKey)
                {
                    case 'w':
                    case 'W':
                        if (y > 0)
                        {
                            y--;
                        }
                        else
                        {
                            y = 0;
                        }
                        break;
                    case 's':
                    case 'S':
                        if (y < Console.BufferHeight - 1)
                        {
                           y++;
                        }
                        else
                        {
                            y = Console.BufferHeight - 1;
                        }
                        break;
                    case 'a':
                    case 'A':
                        if (x > 1)
                        {
                            x -= 2;
                        }
                        else
                        {
                            x = 0;
                        }
                        break;
                    case 'd':
                    case 'D':
                        if (x < Console.BufferWidth - 2)
                        {
                            x += 2;
                        }
                        else
                        {
                            x = Console.BufferWidth - 2;
                        }
                        break;
                }
            
                
        }
    }
}
