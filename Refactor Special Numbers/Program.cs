int input = int.Parse(Console.ReadLine());
int numSum = 0;
int newNum = 0;

for (int i = 1; i <= input; i++)
{
    newNum = i;
while (newNum > 0)
{
        numSum += newNum % 10;
        newNum = newNum / 10;
}
 if (numSum == 5 || numSum == 7 || numSum == 11)
    {
        Console.WriteLine($"{i} -> True");
    }

else
    {
        Console.WriteLine($"{i} -> False");
    }
    numSum = 0;
}



