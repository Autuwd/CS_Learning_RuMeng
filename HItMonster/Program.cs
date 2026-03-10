namespace HItMonster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random hero = new Random();
            int monsterDef = 9;
            int monsterHp = 20;
            Console.WriteLine("按下任意建开始攻击怪兽");
            while (monsterHp > 0)
            {
                int heroAtk = hero.Next(8, 13);
                char getKey = Console.ReadKey(true).KeyChar;
                if (getKey != null)
                {
                    if (heroAtk > monsterDef && monsterHp > 0)
                    {
                        monsterHp -= (heroAtk - monsterDef);
                        Console.WriteLine("对怪兽造成伤害{0}剩余血量{1}", heroAtk - monsterDef, monsterHp);
                    }
                    else
                    {
                        Console.WriteLine("未能击穿地方防御");
                    }
                }
            }
            Console.WriteLine("已打败怪兽");
            Environment.Exit(0);
        }
    }
}
