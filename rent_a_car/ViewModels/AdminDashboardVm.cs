using rent_a_car.Models;

namespace rent_a_car.ViewModels;

public class AdminDashboardVm
{
    public int ActiveVehicles { get; set; }
    public int TotalRentals { get; set; }
    public int ActiveRentals { get; set; }
    public int DueToday { get; set; }

    // Lists for the dashboard tables
    public List<Rental> ActiveRentalList { get; set; } = new();
    public List<Rental> RecentRentalList { get; set; } = new();
    public List<Vehicle> RecentVehicles { get; set; } = new();
}
