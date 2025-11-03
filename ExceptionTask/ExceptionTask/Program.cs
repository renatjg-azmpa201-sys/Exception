using System;
using ExceptionTask.Classes;

namespace ExceptionTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MeetingSchedule meeting = new MeetingSchedule();

            try
            {
                meeting.CreateMeeting();
            }
            catch (ReservedDateIntervalException ex)
            {
                Console.WriteLine($"ReservedDateIntervalException: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Date format is incorrect.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            Console.WriteLine("Program finished.");
            Console.ReadLine();
        }
    }
}
