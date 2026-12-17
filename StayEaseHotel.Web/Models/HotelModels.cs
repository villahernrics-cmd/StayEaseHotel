using System.ComponentModel.DataAnnotations;

namespace StayEaseHotel.Web.Models;

public class Room
{
    public int Id { get; set; }
    [Required, StringLength(12)]
    [Display(Name = "Room number")]
    public string RoomNumber { get; set; } = "";
    [Required]
    [Display(Name = "Room type")]
    public string RoomType { get; set; } = "";
    [Range(typeof(decimal), "1", "1000000")]
    [Display(Name = "Rate per night")]
    public decimal Rate { get; set; }
    public string Status { get; set; } = "Available";
}

public class Reservation
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    [Display(Name = "Guest name")]
    public string GuestName { get; set; } = "";
    [Required]
    [Display(Name = "Room")]
    public string RoomNumber { get; set; } = "";
    [Required, DataType(DataType.Date)]
    [Display(Name = "Check-in date")]
    public DateTime CheckIn { get; set; } = DateTime.Today.AddDays(1);
    [Required, DataType(DataType.Date)]
    [Display(Name = "Check-out date")]
    public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(2);
    public decimal Total { get; set; }
    public string Status { get; set; } = "Confirmed";
}
