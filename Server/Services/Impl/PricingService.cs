using HotelBookingSystem.Models;
using HotelBookingSystem.DTO;

namespace HotelBookingSystem.Services;

public class PricingService
{
    // Returns full breakdown — service owns all pricing knowledge
    public PriceBreakdownDto Calculate(Room room, DateTime start, DateTime end)
    {
        var nights = (end.Date - start.Date).Days;

        if (nights <= 0)
            throw new Exception("Check-out must be after check-in");

        var multiplier  = GetMultiplier(start);
        var seasonName  = GetSeasonName(start);
        var total       = nights * room.Price * multiplier;

        return new PriceBreakdownDto
        {
            Nights            = nights,
            BasePricePerNight = room.Price,
            SeasonName        = seasonName,
            Multiplier        = multiplier,
            Total             = total
        };
    }

    private decimal GetMultiplier(DateTime date) =>
        date.Month switch
        {
            12 or 1 or 2 => 1.30m,
            6 or 7 or 8  => 1.20m,
            4 or 5 or 9  => 1.10m,
            _            => 1.00m
        };

    private string GetSeasonName(DateTime date) =>
        date.Month switch
        {
            12 or 1 or 2 => "Peak Winter",
            6 or 7 or 8  => "Summer",
            4 or 5 or 9  => "Shoulder",
            _            => "Standard"
        };
}