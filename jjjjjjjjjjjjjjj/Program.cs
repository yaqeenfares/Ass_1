double amount = Convert.ToDouble(Console.ReadLine());
if (amount <= 0)
{
    Console.WriteLine("invalid input");
}
else if (amount >= 500)
{
    amount = amount - (amount * 0.20);
}
else if (amount >= 300 && amount < 500)
{
    amount = amount - (amount * 0.10);
}

if (!(amount <= 0))
{
    Console.WriteLine($"Final Price: {amount}");
}
