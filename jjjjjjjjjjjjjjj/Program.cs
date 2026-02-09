double amount = Convert.ToDouble(Console.ReadLine());

if (amount >= 500)
{
    amount = amount - (amount * 0.20);
    Console.WriteLine($"Final Price: {amount}");
}
else if (amount >= 300 && amount < 500)
{
    amount = amount - (amount * 0.10);
    Console.WriteLine($"Final Price: {amount}");
}
else
    Console.WriteLine($"Final Price: {amount}");
//Yaqeen
