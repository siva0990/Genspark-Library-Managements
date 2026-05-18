using System;
using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.UI;

namespace LibraryManagementSystem
{
    internal class Program
    {
        readonly LibraryContext _context;

        public Program()
        {
            _context = new LibraryContext();
        }

        void StartApplication()
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            DotNetEnv.Env.Load();

            try
            {
                var menu = new MenuHandler(_context);
                menu.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Critical Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Details: {ex.InnerException.Message}");
                }
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }

        static void Main(string[] args)
        {
            Program program = new Program();
            program.StartApplication();
        }
    }
}
