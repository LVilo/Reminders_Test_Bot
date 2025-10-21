using Telegram.Bot;





namespace Reminders_test_Bot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Test();
            Console.ReadLine();
        }
        static async Task Test()
        {
            var bot = new TelegramBotClient("8374484204:AAHkNA1-GmclMzK1UhQvFD0ifjHh1RCuIoo");
            var me = await bot.GetMe();
            Console.WriteLine($"Hello, World! I am user {me.Id} and my name is {me.FirstName}.");
        }
    }
}
