decimal input = int.Parse(Console.ReadLine());

decimal sum = 0;

for (decimal i = input; i > 0; i--)
{ 
    decimal number = decimal.Parse(Console.ReadLine());
    sum += number;
}
Console.WriteLine(sum);