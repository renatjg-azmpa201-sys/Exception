using System;

namespace ExceptionTask.Classes
{
    internal class MeetingSchedule
    {

        private readonly DateTime preReservedFrom = new DateTime(2025, 9, 20, 14, 0, 0);
        private readonly DateTime preReservedTo = new DateTime(2025, 9, 20, 15, 0, 0);
        private readonly string preReservedName = "Mr.Renat Qasimli";

        public void CreateMeeting()
        {
        StartInput:
            Console.Write("Enter start date (yyyy-MM-dd HH:mm): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime from))
            {
                Console.WriteLine("Invalid date format. Try again.");
                goto StartInput;
            }

            Console.Write("Enter end date (yyyy-MM-dd HH:mm): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime to))
            {
                Console.WriteLine("Invalid date format. Try again.");
                goto StartInput;
            }

            try
            {
                // Compare properly
                if (DateTime.Compare(to, from) <= 0)
                    throw new ReservedDateIntervalException("End date must be after start date.");

                if ((from < preReservedTo) && (to > preReservedFrom))
                    throw new ReservedDateIntervalException($"This time slot is already reserved by {preReservedName}.");
            }
            catch (ReservedDateIntervalException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                goto StartInput;
            }


        }
    }
}
