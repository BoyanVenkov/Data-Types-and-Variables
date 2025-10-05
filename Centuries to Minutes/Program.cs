double centuries = int.Parse(Console.ReadLine());

double years = Math.Floor(centuries * 100);
double days = Math.Floor(years * 365.2422);
double hours = Math.Floor(days * 24);
double minutes = Math.Floor(hours * 60);


Console.WriteLine($"{centuries:f0} centuries = {years:f0} years = {days:f0} days = {hours:f0} hours = {minutes:f0} minutes");