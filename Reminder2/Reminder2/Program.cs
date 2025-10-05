namespace Reminder;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the month (1-12):");
        int month = int.Parse(Console.ReadLine());

        if (month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month! Please enter a number between 1 and 12.");
            return;
        }

        Console.WriteLine("Enter the year (e.g., 2024):");
        int year = int.Parse(Console.ReadLine());

        int daysInMonth = DateTime.DaysInMonth(year, month);

        Console.WriteLine("\n{0,-20} {1,-15}", "Date", "Grams of Pills");
        Console.WriteLine(new string('-', 35));

        for (int day = 1; day <= daysInMonth; day++)
        {
            DateTime date = new DateTime(year, month, day);

            DayOfWeek dayOfWeek = date.DayOfWeek;

            int gramsOfPills;
            if (dayOfWeek == DayOfWeek.Saturday)
            {
                gramsOfPills = 50;
            }
            else if (dayOfWeek == DayOfWeek.Sunday)
            {
                gramsOfPills = 75;
            }
            else
            {
                gramsOfPills = (day % 2 == 0) ? 75 : 50;
            }
            Console.WriteLine("{0,-20} {1,-25}", date.ToString("\ndddd, MMMM dd, yyyy"), gramsOfPills);
        }



    }
}

