using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Enums;

class Program
{
    private static readonly HttpClient _client =
        new HttpClient { BaseAddress = new Uri("http://localhost:5007/api/") };

    private static readonly JsonSerializerOptions _json = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private static string?  _token;
    private static UserDto? _currentUser;

    static async Task Main()
    {
        while (true)
        {
            if (_token == null)
            {
                Console.WriteLine("\n=== HOTEL BOOKING SYSTEM ===");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                switch (Console.ReadLine())
                {
                    case "1": await Register(); break;
                    case "2": await Login();    break;
                    case "0": return;
                }
            }
            else
            {
                await MainMenu();

                Console.WriteLine("\n1. Continue");
                Console.WriteLine("2. Logout");
                Console.WriteLine("0. Exit");

                var c = Console.ReadLine();
                if (c == "2") Logout();
                else if (c == "0") return;
            }
        }
    }

    private static async Task Register()
    {
        Console.WriteLine("\n--- REGISTER ---");
        Console.WriteLine("1. User");
        Console.WriteLine("2. Admin");
        Console.Write("Choose: ");

        string role = Console.ReadLine() == "2" ? "Admin" : "User";

        if (role == "Admin")
        {
            Console.Write("Admin code: ");
            if (Console.ReadLine() != "1234")
            {
                Console.WriteLine("Invalid code. Registering as User.");
                role = "User";
            }
        }

        var name  = ReadName("Name");
        var email = ReadEmail("Email");
        var phone = ReadPhone("Phone");
        var pass  = ReadPassword("Password");

        var resp = await _client.PostAsJsonAsync("auth/register", new UserCreateDto
        {
            Name = name, Email = email, PhoneNo = phone, Password = pass, Role = role
        });

        Console.WriteLine(resp.IsSuccessStatusCode
            ? "Registered successfully."
            : "Registration failed: " + await resp.Content.ReadAsStringAsync());
    }

    private static async Task Login()
    {
        var email = ReadEmail("Email");
        var pass  = ReadPassword("Password");

        var resp = await _client.PostAsJsonAsync("auth/login",
            new LoginDto { Email = email, Password = pass });

        var body = await resp.Content.ReadAsStringAsync();

        if (!resp.IsSuccessStatusCode)
        {
            Console.WriteLine("Login failed: " + body);
            return;
        }

        var result = JsonSerializer.Deserialize<LoginResponse>(body, _json);
        SetToken(result!.Token);
        _currentUser = result.User;

        Console.WriteLine($"Welcome, {_currentUser!.Name} ({_currentUser.Role})");
    }

    private static void Logout()
    {
        _token       = null;
        _currentUser = null;
        _client.DefaultRequestHeaders.Authorization = null;
        Console.WriteLine("Logged out.");
    }

    private static async Task MainMenu()
    {
        Console.WriteLine("\n--- MENU ---");
        Console.WriteLine("1. My Bookings");
        Console.WriteLine("2. Book a Room");

        if (IsAdmin())
        {
            Console.WriteLine("\n--- ADMIN ---");
            Console.WriteLine("3.  View All Users");
            Console.WriteLine("4.  View All Bookings");
            Console.WriteLine("5.  View All Payments");
            Console.WriteLine("6.  View Rooms");
            Console.WriteLine("7.  Add Room");
            // Console.WriteLine("8.  Update Room");
            // Console.WriteLine("9.  Delete Room");
            Console.WriteLine("8.  Create Admin");
        }

        Console.Write("\nChoose: ");
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":  await ViewMyBookings(); break;
            case "2":  await BookRoom();       break;
            case "3":  if (IsAdmin()) await ViewUsers();       break;
            case "4":  if (IsAdmin()) await ViewAllBookings(); break;
            case "5":  if (IsAdmin()) await ViewAllPayments(); break;
            case "6":  if (IsAdmin()) await ViewRooms();       break;
            case "7":  if (IsAdmin()) await AddRoom();         break;
            // case "8":  if (IsAdmin()) await UpdateRoom();      break;
            // case "9":  if (IsAdmin()) await DeleteRoom();      break;
            case "8": if (IsAdmin()) await CreateAdmin();     break;
            default:   Console.WriteLine("Invalid option.");   break;
        }
    }

    private static async Task BookRoom()
    {
        Console.WriteLine("\n--- SEASONAL PRICING ---");
        Console.WriteLine("  Prices vary based on your check-in month:");
        Console.WriteLine("  +---------------------------------+---------+");
        Console.WriteLine("  | Season                         | Markup  |");
        Console.WriteLine("  +---------------------------------+---------+");
        Console.WriteLine("  | Peak Winter  (Dec, Jan, Feb)   |  +30%   |");
        Console.WriteLine("  | Summer       (Jun, Jul, Aug)   |  +20%   |");
        Console.WriteLine("  | Shoulder     (Apr, May, Sep)   |  +10%   |");
        Console.WriteLine("  | Standard     (Mar, Oct, Nov)   |   +0%   |");
        Console.WriteLine("  +---------------------------------+---------+");
        Console.WriteLine("  Multiplier is applied to all nights based on check-in month.");

        var start = ReadFutureDate("Check-in");
        var end   = ReadFutureDate("Check-out", mustBeAfter: start);

        var rooms = await _client.GetFromJsonAsync<RoomDto[]>("room", _json);

        if (rooms == null || rooms.Length == 0)
        {
            Console.WriteLine("No rooms available.");
            return;
        }

        Console.WriteLine("\n--- AVAILABLE ROOMS ---");
        Console.WriteLine($"  {"ID",-5} {"Room",-8} {"Type",-14} {"Base/night"}");
        Console.WriteLine($"  {new string('-', 42)}");

        foreach (var r in rooms)
            Console.WriteLine($"  [{r.Id,-3}] {r.RoomNumber,-8} {r.Type,-14} Rs.{r.Price:F2}");

        Console.WriteLine("\n  Final price is calculated by the server after you select a room.");

        var roomId = ReadRoomId(rooms);
        if (roomId == 0) return;

        var resp = await _client.PostAsJsonAsync("booking", new BookingCreateDto
        {
            UserId    = _currentUser!.Id,
            RoomId    = roomId,
            StartDate = start,
            EndDate   = end
        });

        if (!resp.IsSuccessStatusCode)
        {
            Console.WriteLine("Booking failed: " + await resp.Content.ReadAsStringAsync());
            return;
        }

        var booking = await resp.Content.ReadFromJsonAsync<BookingDto>(_json);

        PrintBookingBreakdown(booking!);

        Console.Write("\nProceed to payment now? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
            await ProcessPayment(booking!);
        else
            Console.WriteLine("You can pay later from My Bookings.");
    }

    private static async Task ViewMyBookings()
    {
        var bookings = await _client.GetFromJsonAsync<BookingDto[]>(
            $"booking/user/{_currentUser!.Id}", _json);

        if (bookings == null || bookings.Length == 0)
        {
            Console.WriteLine("No bookings found.");
            return;
        }

        Console.WriteLine("\n--- MY BOOKINGS ---");
        PrintBookingList(bookings, showUserId: false);

        Console.WriteLine("\n  [P] Pay for a pending booking");
        Console.WriteLine("  [V] View payment receipt");
        Console.WriteLine("  [R] Request refund");
        Console.WriteLine("  [C] Cancel a booking");
        Console.WriteLine("  [0] Back");
        Console.Write("Choose: ");

        switch (Console.ReadLine()?.ToUpper())
        {
            case "P": await PayForBooking(bookings);   break;
            case "V": await ViewReceipt(bookings);     break;
            case "R": await RequestRefund(bookings);   break;
            case "C": await CancelMyBooking(bookings); break;
        }
    }

    private static async Task PayForBooking(BookingDto[] bookings)
    {
        var payable = bookings
            .Where(b => b.Status == BookingStatus.Pending
                     && (b.Payment == null || b.Payment.Status == PaymentStatus.Failed))
            .ToArray();

        if (payable.Length == 0)
        {
            Console.WriteLine("No pending unpaid bookings.");
            return;
        }

        Console.WriteLine("\n--- PENDING BOOKINGS ---");
        for (int i = 0; i < payable.Length; i++)
        {
            var b     = payable[i];
            var label = b.Payment?.Status == PaymentStatus.Failed ? "[RETRY]" : "[PAY]  ";
            Console.WriteLine($"  {i + 1}. {label} Booking ID:{b.Id} | " +
                              $"Room:{b.Room?.RoomNumber ?? b.RoomId.ToString()} | " +
                              $"{b.StartDate:yyyy-MM-dd} -> {b.EndDate:yyyy-MM-dd} | " +
                              $"Amount Due: Rs.{b.TotalPrice:F2}");
        }

        Console.Write("\nEnter number (0 to back): ");
        if (!int.TryParse(Console.ReadLine(), out var choice) || choice == 0) return;
        if (choice < 1 || choice > payable.Length) { Console.WriteLine("Invalid."); return; }

        await ProcessPayment(payable[choice - 1]);
    }

    private static async Task ProcessPayment(BookingDto booking)
    {
        Console.WriteLine("\n--- PAYMENT SUMMARY ---");
        PrintBookingBreakdown(booking);

        Console.WriteLine("\n  Payment Methods:");
        Console.WriteLine("    1. Credit / Debit Card  (simulated)");
        Console.WriteLine("    2. UPI                  (simulated)");
        Console.WriteLine("    3. Net Banking          (simulated)");
        Console.Write("Choose method (0 to cancel): ");

        var method = Console.ReadLine();
        if (method == "0") { Console.WriteLine("Payment cancelled."); return; }

        var methodName = method switch
        {
            "1" => "Credit / Debit Card",
            "2" => "UPI",
            "3" => "Net Banking",
            _   => null
        };

        if (methodName == null) { Console.WriteLine("Invalid method."); return; }

        Console.WriteLine($"\nProcessing Rs.{booking.TotalPrice:F2} via {methodName}...");

        var resp = await _client.PostAsJsonAsync("payment", new PaymentCreateDto
        {
            BookingId = booking.Id,
            Amount    = booking.TotalPrice
        });

        var body = await resp.Content.ReadAsStringAsync();

        if (!resp.IsSuccessStatusCode)
        {
            Console.WriteLine("Payment FAILED");
            Console.WriteLine("Reason : " + body);
            Console.WriteLine("Booking remains Pending. Retry from My Bookings.");
            return;
        }

        var payment = JsonSerializer.Deserialize<PaymentDto>(body, _json);

        Console.WriteLine("Payment SUCCESSFUL");
        Console.WriteLine($"  Payment ID : {payment!.Id}");
        Console.WriteLine($"  Amount     : Rs.{payment.Amount:F2}");
        Console.WriteLine($"  Method     : {methodName}");
        Console.WriteLine($"  Status     : {payment.Status}");
        Console.WriteLine("  Booking    : CONFIRMED");
    }

    private static async Task ViewReceipt(BookingDto[] bookings)
    {
        var paid = bookings.Where(b => b.Payment != null).ToArray();

        if (paid.Length == 0)
        {
            Console.WriteLine("No payment receipts found.");
            return;
        }

        Console.WriteLine("\n--- SELECT BOOKING ---");
        for (int i = 0; i < paid.Length; i++)
        {
            var b = paid[i];
            Console.WriteLine($"  {i + 1}. Booking ID:{b.Id} | " +
                              $"{b.StartDate:yyyy-MM-dd} -> {b.EndDate:yyyy-MM-dd} | " +
                              $"Payment: {b.Payment!.Status}");
        }

        Console.Write("\nEnter number (0 to back): ");
        if (!int.TryParse(Console.ReadLine(), out var choice) || choice == 0) return;
        if (choice < 1 || choice > paid.Length) { Console.WriteLine("Invalid."); return; }

        var selected = paid[choice - 1];

        var booking = await _client.GetFromJsonAsync<BookingDto>(
            $"booking/{selected.Id}", _json);

        if (booking == null) { Console.WriteLine("Booking not found."); return; }

        Console.WriteLine("\n--- RECEIPT ---");
        PrintBookingBreakdown(booking);
        Console.WriteLine($"  Payment ID : {booking.Payment!.Id}");
        Console.WriteLine($"  Paid       : Rs.{booking.Payment.Amount:F2}");
        Console.WriteLine($"  Status     : {booking.Payment.Status}");
        Console.WriteLine("  ---------------");
    }

    private static async Task RequestRefund(BookingDto[] bookings)
    {
        var refundable = bookings
            .Where(b => b.Payment?.Status == PaymentStatus.Success
                     && b.Status == BookingStatus.Confirmed)
            .ToArray();

        if (refundable.Length == 0)
        {
            Console.WriteLine("No refundable bookings.");
            Console.WriteLine("Only Confirmed bookings with a successful payment qualify.");
            return;
        }

        Console.WriteLine("\n--- REFUNDABLE BOOKINGS ---");
        for (int i = 0; i < refundable.Length; i++)
        {
            var b = refundable[i];
            Console.WriteLine($"  {i + 1}. Booking ID:{b.Id} | " +
                              $"{b.StartDate:yyyy-MM-dd} -> {b.EndDate:yyyy-MM-dd} | " +
                              $"Paid: Rs.{b.Payment!.Amount:F2}");
        }

        Console.Write("\nEnter number (0 to back): ");
        if (!int.TryParse(Console.ReadLine(), out var choice) || choice == 0) return;
        if (choice < 1 || choice > refundable.Length) { Console.WriteLine("Invalid."); return; }

        var selected = refundable[choice - 1];

        Console.Write($"\nRefund Rs.{selected.Payment!.Amount:F2} for Booking ID {selected.Id}? (y/n): ");
        if (Console.ReadLine()?.ToLower() != "y") return;

        var resp = await _client.PostAsync($"payment/{selected.Payment.Id}/refund", null);

        if (resp.IsSuccessStatusCode)
        {
            Console.WriteLine($"Refund of Rs.{selected.Payment.Amount:F2} processed.");
            Console.WriteLine("Payment -> Refunded | Booking -> Cancelled");
        }
        else
            Console.WriteLine("Refund failed: " + await resp.Content.ReadAsStringAsync());
    }

    private static async Task CancelMyBooking(BookingDto[] bookings)
    {
        var cancellable = bookings
            .Where(b => b.Status == BookingStatus.Pending
                     || b.Status == BookingStatus.Confirmed)
            .ToArray();

        if (cancellable.Length == 0)
        {
            Console.WriteLine("No cancellable bookings.");
            return;
        }

        Console.WriteLine("\n--- CANCELLABLE BOOKINGS ---");
        for (int i = 0; i < cancellable.Length; i++)
        {
            var b = cancellable[i];
            Console.WriteLine($"  {i + 1}. Booking ID:{b.Id} | " +
                              $"Status:{b.Status} | Total: Rs.{b.TotalPrice:F2}");

            if (b.Payment?.Status == PaymentStatus.Success)
                Console.WriteLine("       Already paid. Use [R] Refund to recover your money first.");
        }

        Console.Write("\nEnter number to cancel (0 to back): ");
        if (!int.TryParse(Console.ReadLine(), out var choice) || choice == 0) return;
        if (choice < 1 || choice > cancellable.Length) { Console.WriteLine("Invalid."); return; }

        var selected = cancellable[choice - 1];

        Console.Write($"Confirm cancel Booking ID {selected.Id}? (y/n): ");
        if (Console.ReadLine()?.ToLower() != "y") return;

        var resp = await _client.DeleteAsync($"booking/{selected.Id}");

        Console.WriteLine(resp.IsSuccessStatusCode
            ? "Booking cancelled."
            : "Failed: " + await resp.Content.ReadAsStringAsync());
    }

    private static async Task ViewAllBookings()
    {
        var bookings = await _client.GetFromJsonAsync<BookingDto[]>("booking", _json);

        if (bookings == null || bookings.Length == 0)
        {
            Console.WriteLine("No bookings found.");
            return;
        }

        Console.WriteLine("\n--- ALL BOOKINGS ---");
        PrintBookingList(bookings, showUserId: true);

        Console.Write("\nEnter Booking ID to cancel (0 to back): ");
        if (!int.TryParse(Console.ReadLine(), out var id) || id == 0) return;

        var resp = await _client.DeleteAsync($"booking/{id}");
        Console.WriteLine(resp.IsSuccessStatusCode
            ? "Cancelled."
            : "Failed: " + await resp.Content.ReadAsStringAsync());
    }

    private static async Task ViewAllPayments()
    {
        var payments = await _client.GetFromJsonAsync<PaymentDto[]>("payment", _json);

        if (payments == null || payments.Length == 0)
        {
            Console.WriteLine("No payments found.");
            return;
        }

        Console.WriteLine("\n--- ALL PAYMENTS ---");
        Console.WriteLine($"  {"ID",-6} {"Booking",-10} {"Amount",-14} {"Status"}");
        Console.WriteLine($"  {new string('-', 46)}");

        foreach (var p in payments)
            Console.WriteLine($"  {p.Id,-6} {p.BookingId,-10} Rs.{p.Amount,-11:F2} {p.Status}");

        Console.WriteLine($"  {new string('-', 46)}");

        var success  = payments.Where(p => p.Status == PaymentStatus.Success).Sum(p => p.Amount);
        var refunded = payments.Where(p => p.Status == PaymentStatus.Refunded).Sum(p => p.Amount);
        var pending  = payments.Where(p => p.Status == PaymentStatus.Pending).Sum(p => p.Amount);
        var failed   = payments.Where(p => p.Status == PaymentStatus.Failed).Sum(p => p.Amount);

        Console.WriteLine($"  Collected : Rs.{success:F2}");
        Console.WriteLine($"  Refunded  : Rs.{refunded:F2}");
        Console.WriteLine($"  Pending   : Rs.{pending:F2}");
        Console.WriteLine($"  Failed    : Rs.{failed:F2}");
    }

    private static async Task ViewUsers()
    {
        var users = await _client.GetFromJsonAsync<UserDto[]>("user", _json);
        Console.WriteLine("\n--- USERS ---");
        foreach (var u in users!)
            Console.WriteLine($"  {u.Id} | {u.Name,-20} | {u.Email,-30} | {u.Role}");
    }

    private static async Task ViewRooms()
    {
        var rooms = await _client.GetFromJsonAsync<RoomDto[]>("room", _json);
        Console.WriteLine("\n--- ROOMS ---");
        foreach (var r in rooms!)
            Console.WriteLine($"  {r.Id} | {r.RoomNumber,-8} | {r.Type,-12} | Rs.{r.Price:F2}/night");
    }

    private static async Task AddRoom()
    {
        var num   = ReadRoomNumber("Room Number");
        var type  = ReadRoomType("Room Type");
        var price = ReadPrice("Price per night (Rs.)");

        var resp = await _client.PostAsJsonAsync("room",
            new RoomCreateDto { RoomNumber = num, Type = type, Price = price });

        Console.WriteLine(resp.IsSuccessStatusCode ? "Room added." : "Failed.");
    }

    // private static async Task UpdateRoom()
    // {
    //     Console.Write("Room ID: ");
    //     if (!int.TryParse(Console.ReadLine(), out var id) || id <= 0)
    //     {
    //         Console.WriteLine("Invalid ID.");
    //         return;
    //     }

    //     var price = ReadPrice("New price per night (Rs.)");

    //     var resp = await _client.PutAsJsonAsync($"room/{id}",
    //         new RoomDto { Id = id, Price = price });

    //     Console.WriteLine(resp.IsSuccessStatusCode
    // ? "Success"
    // : $"Failed: {await resp.Content.ReadAsStringAsync()}");
    // }

    // private static async Task DeleteRoom()
    // {
    //     Console.Write("Room ID: ");
    //     if (!int.TryParse(Console.ReadLine(), out var id) || id <= 0)
    //     {
    //         Console.WriteLine("Invalid ID.");
    //         return;
    //     }

    //     var resp = await _client.DeleteAsync($"room/{id}");
    //     Console.WriteLine(resp.IsSuccessStatusCode
    // ? "Success"
    // : $"Failed: {await resp.Content.ReadAsStringAsync()}");
    // }

    private static async Task CreateAdmin()
    {
        var name  = ReadName("Name");
        var email = ReadEmail("Email");
        var phone = ReadPhone("Phone");
        var pass  = ReadPassword("Password");

        var resp = await _client.PostAsJsonAsync("auth/register", new UserCreateDto
        {
            Name = name, Email = email, PhoneNo = phone, Password = pass, Role = "Admin"
        });

        Console.WriteLine(resp.IsSuccessStatusCode ? "Admin created." : "Failed.");
    }

    private static void PrintBookingBreakdown(BookingDto b)
    {
        var bd = b.PriceBreakdown;

        Console.WriteLine($"  Booking ID : {b.Id}");
        Console.WriteLine($"  Room       : {b.Room?.RoomNumber ?? b.RoomId.ToString()} ({b.Room?.Type ?? "-"})");
        Console.WriteLine($"  Check-in   : {b.StartDate:yyyy-MM-dd}");
        Console.WriteLine($"  Check-out  : {b.EndDate:yyyy-MM-dd}");

        if (bd != null)
        {
            Console.WriteLine($"  Nights     : {bd.Nights}");
            Console.WriteLine($"  Base rate  : Rs.{bd.BasePricePerNight:F2} / night");
            Console.WriteLine($"  Season     : {bd.SeasonName} (x{bd.Multiplier:F2})");
            Console.WriteLine($"  {new string('-', 35)}");
            Console.WriteLine($"  Total      : Rs.{bd.Total:F2}");
        }
        else
        {
            Console.WriteLine($"  {new string('-', 35)}");
            Console.WriteLine($"  Total      : Rs.{b.TotalPrice:F2}");
        }

        Console.WriteLine($"  Status     : {b.Status}");
    }

    private static void PrintBookingList(BookingDto[] bookings, bool showUserId)
    {
        foreach (var b in bookings)
        {
            var payTag = b.Payment != null
                ? $"{b.Payment.Status} (Rs.{b.Payment.Amount:F2})"
                : "Not paid";

            var room = b.Room?.RoomNumber ?? b.RoomId.ToString();

            if (showUserId)
                Console.Write($"  ID:{b.Id} | User:{b.UserId} | ");
            else
                Console.Write($"  ID:{b.Id} | ");

            Console.WriteLine($"Room:{room} | " +
                              $"{b.StartDate:yyyy-MM-dd} -> {b.EndDate:yyyy-MM-dd} | " +
                              $"Rs.{b.TotalPrice:F2} | {b.Status} | {payTag}");
        }
    }

    private static string ReadName(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            { Console.WriteLine("  Cannot be empty."); continue; }

            if (input.Length < 2)
            { Console.WriteLine("  Must be at least 2 characters."); continue; }

            if (!input.All(c => char.IsLetter(c) || c == ' '))
            { Console.WriteLine("  Name can only contain letters and spaces."); continue; }

            return input;
        }
    }

    private static string ReadEmail(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            { Console.WriteLine("  Cannot be empty."); continue; }

            var atIndex = input.IndexOf('@');
            if (atIndex <= 0 || atIndex == input.Length - 1)
            { Console.WriteLine("  Invalid email format."); continue; }

            var domain = input[(atIndex + 1)..];
            if (!domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.'))
            { Console.WriteLine("  Invalid email format."); continue; }

            return input;
        }
    }

    private static string ReadPhone(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            { Console.WriteLine("  Cannot be empty."); continue; }

            if (!input.All(char.IsDigit))
            { Console.WriteLine("  Phone number can only contain digits."); continue; }

            if (input.Length < 10 || input.Length > 15)
            { Console.WriteLine("  Phone number must be between 10 and 15 digits."); continue; }

            return input;
        }
    }

    private static string ReadPassword(string label = "Password")
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string pass = "";
            ConsoleKey key;

            while ((key = Console.ReadKey(true).Key) != ConsoleKey.Enter)
            {
                if (key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass[..^1];
                    Console.Write("\b \b");
                }
                else if (!char.IsControl((char)key))
                {
                    pass += (char)key;
                    Console.Write("*");
                }
            }

            Console.WriteLine();

            if (pass.Length < 8)
            { Console.WriteLine("  Password must be at least 8 characters."); continue; }

            return pass;
        }
    }

    private static DateTime ReadFutureDate(string label, DateTime? mustBeAfter = null)
    {
        while (true)
        {
            Console.Write($"{label} (yyyy-mm-dd): ");
            var input = Console.ReadLine()?.Trim();

            if (!DateTime.TryParse(input, out var date))
            { Console.WriteLine("  Invalid date format. Use yyyy-mm-dd."); continue; }

            if (date.Date < DateTime.Today.AddDays(1))
            { Console.WriteLine("  Date must be at least tomorrow."); continue; }

            if (mustBeAfter.HasValue && date.Date <= mustBeAfter.Value.Date)
            { Console.WriteLine($"  Must be after {mustBeAfter.Value:yyyy-MM-dd}."); continue; }

            return date;
        }
    }

    private static int ReadRoomId(RoomDto[] rooms)
    {
        while (true)
        {
            Console.Write("Enter Room ID (0 to cancel): ");
            var input = Console.ReadLine()?.Trim();

            if (!int.TryParse(input, out var id))
            { Console.WriteLine("  Please enter a valid number."); continue; }

            if (id == 0) return 0;

            if (rooms.All(r => r.Id != id))
            { Console.WriteLine("  No room with that ID. Pick from the list above."); continue; }

            return id;
        }
    }

    private static decimal ReadPrice(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (!decimal.TryParse(input, out var price))
            { Console.WriteLine("  Please enter a valid number."); continue; }

            if (price <= 0)
            { Console.WriteLine("  Price must be greater than 0."); continue; }

            return price;
        }
    }

    private static string ReadRoomNumber(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            { Console.WriteLine("  Cannot be empty."); continue; }

            if (input.Length > 10)
            { Console.WriteLine("  Room number must be 10 characters or less."); continue; }

            if (!input.All(char.IsLetterOrDigit))
            { Console.WriteLine("  Room number can only contain letters and digits."); continue; }

            return input;
        }
    }

    private static string ReadRoomType(string label)
    {
        while (true)
        {
            Console.WriteLine($"{label}:");
            Console.WriteLine("  1. Single");
            Console.WriteLine("  2. Double");
            Console.WriteLine("  3. Deluxe");
            Console.WriteLine("  4. Suite");
            Console.Write("Choose: ");

            var type = Console.ReadLine()?.Trim() switch
            {
                "1" => "Single",
                "2" => "Double",
                "3" => "Deluxe",
                "4" => "Suite",
                _   => null
            };

            if (type == null)
            { Console.WriteLine("  Please choose 1, 2, 3, or 4."); continue; }

            return type;
        }
    }

    private static void SetToken(string token)
    {
        _token = token;
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    private static bool IsAdmin() => _currentUser?.Role == "Admin";
}