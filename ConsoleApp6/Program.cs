using System.Linq.Expressions;
using System.Reflection.Metadata;

string[] userInfo = new string[2];

Start:Console.WriteLine("1. Sign in\t\t\t2.Sign up\n");switch (Console.ReadLine())
{
    case "1":

        Console.Clear();
        Console.WriteLine("You haven't got an account.");
        goto Start;

    case "2":

        Console.Clear();
        Console.WriteLine("Let's sign up! Enter your nickname:");
        goto SignUp;

    default:

        Console.Clear();
        goto Start;
}

SignUp:
string? nickname = Console.ReadLine();
Console.Clear();

Console.WriteLine("Password:");
string? password = Console.ReadLine();

RepeatPassword:
Console.WriteLine("Repeat password:");
string? repeatPassword = Console.ReadLine();

if (repeatPassword == password)
{
    Console.Clear();
    Console.WriteLine($"Welcome, {nickname}!");

    userInfo[0] = nickname;
    userInfo[1] = password;

    goto SignIn;
}

else
{
    Console.Clear();
    Console.WriteLine("Wrong password!");
    Console.ReadLine();
    goto RepeatPassword;
}

SignIn:
Console.WriteLine("Let's sign in! Nickname:");if (Console.ReadLine() == nickname)
{
    Console.Clear();
    Console.WriteLine("Password:");

    if (Console.ReadLine() == password)
    {
        Console.Clear();
        Console.WriteLine("Your nickname and password:");

        foreach (string info in userInfo)
        {
            Console.WriteLine($"{info}");
        }
    }
}else
{
    Console.WriteLine("User not found");
    goto SignIn;
}