using System.Threading.Tasks.Dataflow;

Random random = new Random();
int daysUntilExpiration = random.Next(12);
int discountPercentage = 0;

if (daysUntilExpiration <= 10 && daysUntilExpiration > 5)
{
    Console.WriteLine($"Your subscription will expire in {daysUntilExpiration} days. Renew now!");
}

if (daysUntilExpiration <= 5 && daysUntilExpiration > 1)
{
    Console.WriteLine($"Your subscription will expire in {daysUntilExpiration} days.");
    discountPercentage = 10;
    Console.WriteLine($"Renew now and save {discountPercentage}%!");
}

if (daysUntilExpiration <= 1 && daysUntilExpiration >= 0)
{
    Console.WriteLine("Your subscription expires within a day!");
    discountPercentage = 20;
    Console.WriteLine($"Renew now and save {discountPercentage}%!");
}

if (daysUntilExpiration == 0)
{
    Console.WriteLine("Your subscription has expired.");
}

if (daysUntilExpiration == 11)
{
    Console.WriteLine(" ");
}