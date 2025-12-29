namespace TechnicalAssesmentBackendDeveloper;

class Booking
{
    private string GuestName { get; set; }
    private string RoomNumber { get; set; }
    private DateTime CheckInDate { get; set; }
    private DateTime CheckOutDate { get; set; }
    private double RatePerDay{ get; set; } 
    private double Discount { get; set; }
    private double TotalAmount { get; set; }

    public double GetAmountOwed()
    {
        TotalAmount = GetTotalDate() * RatePerDay;
        TotalAmount = TotalAmount - (TotalAmount * Discount / 100);
        return TotalAmount;
    }

    public int GetTotalDate()
    {
        return (CheckOutDate - CheckInDate).Days;
    }

    public async Task BookRoom(string name, string room, DateTime checkin, DateTime checkout, double rate, double discountRate)
    {
        GuestName = name;
        RoomNumber = room;
        CheckInDate = checkin;
        CheckOutDate = checkout;
        RatePerDay = rate;
        Discount = discountRate;

        await LogBookingDetailsAsync();

        Console.WriteLine("Room Booked for " + GuestName);
        Console.WriteLine("Room No: " + RoomNumber);
        Console.WriteLine("Check-In: " + CheckInDate.ToString());
        Console.WriteLine("Check-Out: " + CheckOutDate.ToString());
        Console.WriteLine("Total Days: " + GetTotalDate());
        Console.WriteLine("Amount: " + GetAmountOwed());
    }

    public async Task LogBookingDetailsAsync()
    {
        // Simulate writing to a log file or remote system
        await Task.Delay(1000);
        Console.WriteLine("Booking log saved.");
    }

    public void Cancel()
    {
        GuestName = null;
        RoomNumber = null;
        CheckInDate = DateTime.MinValue;
        CheckOutDate = DateTime.MinValue;
        RatePerDay = 0;
        Discount = 0;
        TotalAmount = 0;

        Console.WriteLine("Booking cancelled");
    }
}

public static class AppHost
{
    static async Task Run(string[] args)
    {
        Booking b = new Booking();
        await b.BookRoom("Alice", "101", DateTime.Now, DateTime.Now.AddDays(3), 150.5, 10);
        b.Cancel();
    }
}