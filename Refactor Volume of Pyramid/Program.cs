Console.Write("Length: ");

double a = double.Parse(Console.ReadLine());

Console.Write("Width: ");

double b = double.Parse(Console.ReadLine());

Console.Write("Height: ");

double V = double.Parse(Console.ReadLine());

V = (a * b * V) / 3;

Console.WriteLine($"Pyramid Volume: {V:f2}");