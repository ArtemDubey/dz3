Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Start program... ");
int HP = 100;
double money = 100;
double happy = 50;
double satiety = 5;
while (true)
{
    if (HP <= 0)
    {
        Console.WriteLine("You died");
        break;
    }
    if (happy <= 0)
    {
        Console.WriteLine("You go to window");
        break;
    }
    if (satiety <= 0)
    {
        Console.WriteLine("You hungry ");
        break;
    }

    Console.Write("Enter comand(help): ");

    var result = Console.ReadLine();
    if (result.ToLower().StartsWith("sleep"))
        if (result == "sleep")
        {
            Console.WriteLine("Enter sleep duratiob");
            var sleepTime = Console.ReadLine();
            if (Sleep(sleepTime))
            {
                Console.WriteLine("User was sleeping");

            }
            else
            {
                Console.WriteLine("Incorrect data");
            }
            Console.WriteLine($"Info: HP: {HP} Happy: {happy}  Money: {money} Satiety: {satiety}");
        }
    if (result == "help") Console.WriteLine("sleep, paru, cs, eat, work, shoping");
    if (result == "paru")
    {
        Console.WriteLine("Enter count par");
        var count = Console.ReadLine();
        if (Paru(count))
        {
            Console.WriteLine("User was go to paru");

        }
        else
        {
            Console.WriteLine("Incorrect data");
        }
        Console.WriteLine($"Info: HP: {HP} Happy: {happy}  Money: {money} Satiety: {satiety}");
    }
    if (result == "cs")
    {
        Console.WriteLine("Enter game hours ");
        var gameTime = Console.ReadLine();
        if (CS(gameTime))
        {
            Console.WriteLine("User was playing");

        }
        else
        {
            Console.WriteLine("Incorrect data");
        }
        Console.WriteLine($"Info: HP: {HP} Happy: {happy}  Money: {money} Satiety: {satiety}");
    }
    if (result == "eat")
    {
        Console.WriteLine("Enter calories ");
        var calories = Console.ReadLine();
        if (Eat(calories))
        {
            Console.WriteLine("User was eating");

        }
        else
        {
            Console.WriteLine("Incorrect data");
        }
        Console.WriteLine($"Info: HP: {HP} Happy: {happy}  Money: {money} Satiety: {satiety}");
    }
    if (result == "work")
    {
        Console.WriteLine("Enter work hours");
        var hours = Console.ReadLine();
        if (Work(hours))
        {
            Console.WriteLine("User was work");

        }
        else
        {
            Console.WriteLine("Incorrect data");
        }
        Console.WriteLine($"Info: HP: {HP} Happy: {happy}  Money: {money} Satiety: {satiety}");
    }
    if (result == "shoping")
    {
        Console.WriteLine("Enter shoping time");
        var shopingTime = Console.ReadLine();
        if (Shopingwithgirlfriend(shopingTime))
        {
            Console.WriteLine("User was shoping");

        }
        else
        {
            Console.WriteLine("Incorrect data");
        }
        Console.WriteLine($"Info: HP: {HP} Happy: {happy}  Money: {money} Satiety: {satiety}");
    }
}
bool Sleep(string hours)
{
    if (int.TryParse(hours, out int num))
    {
        if (num > 20 && num < 30) HP -= 20;
        else if (num > 30 || num < 0) Console.WriteLine("Ви вели невірні дані, ваша спроба незараховано");
        return true;
    }
    else
    {
        return false;
    }

}
bool Paru(string count)
{
    if (int.TryParse(count, out int num))
    {
        if (num > 1 && num < 10)
        {
            HP -= 30;
            happy -= 20;
            satiety -= 1;

        }
        else if (num > 10 || num < 0) Console.WriteLine("Ви вели невірні дані, ваша спроба незараховано");
        return true;
    }
    else
    {
        return false;
    }

}
bool CS(string hours)
{
    if (int.TryParse(hours, out int num))
    {
        if (num < 5)
        {
            happy -= 20;
            money += 10;
            satiety -= 1;
        }
        else if (num > 5 && num < 20)
        {
            happy += 40;
            satiety -= 2;
        }
        else if (num > 20 || num < 0) Console.WriteLine("Ви вели невірні дані, ваша спроба незараховано");
        return true;
    }
    else
    {
        return false;
    }

}
bool Eat(string calories)
{
    if (int.TryParse(calories, out int num))
    {
        if (num > 700 && num < 5000)
        {
            HP += 20;
            satiety += 2;
            happy += 10;
        }
        else if (num > 0 && num < 701)
        {
            HP += 10;
            satiety += 1;
            happy += 5;
        }
        else if (num > 5000 || num < 0) Console.WriteLine("Ви вели невірні дані, ваша спроба незараховано");
        return true;
    }
    else
    {
        return false;
    }

}
bool Work(string hours)
{
    if (int.TryParse(hours, out int num))
    {
        if (num > 8 && num < 15)
        {
            HP -= 20;
            money += 20;
        }
        else if (num > 0 && num < 9)
        {
            HP -= 5;
            money += 10;
        }
        else if (num > 14 || num < 0) Console.WriteLine("Ви вели невірні дані, ваша спроба незараховано");
        return true;
    }
    else
    {
        return false;
    }

}
bool Shopingwithgirlfriend(string hours)
{
    if (int.TryParse(hours, out int num))
    {
        if (num > 3 && num < 9)
        {
            HP -= 20;
            money -= 50;
            happy -= 20;
        }
        else if (num > 0 && num < 3)
        {
            money -= 20;
        }
        else if (num > 8 || num < 0) Console.WriteLine("Ви вели невірні дані, ваша спроба незараховано");
        return true;
    }
    else
    {
        return false;
    }

}