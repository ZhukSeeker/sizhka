using StudyTests;

/*Console.WriteLine("What you wanna do?");
string operation = Console.ReadLine();
int a = 15;
int b = 3;

if (b == 0 && operation == "/")
{
    Console.WriteLine("Cannot divide on 0");
}

if (operation != "+" && operation != "-" && operation != "/" && operation != "*")
{
    Console.WriteLine("Invalid operation");
}


switch (operation)
{
    case "+":
        Console.WriteLine(a + b);
        break;
    case "-":
        Console.WriteLine(a - b);
        break;
    case "/":
        Console.WriteLine(a / b);
        break;
    case "*":
        Console.WriteLine(a * b);
        break;
}

Console.WriteLine("Enter longass sentence");
string longAss = Console.ReadLine();
string penis = "Penis";


Console.WriteLine(longAss + penis);


namespace StudyTests
{
    class Program
    {
        static void Main()
        {
            BankAccount myBankAccount = new BankAccount();
            myBankAccount.OwnerName = "Arthur";
            myBankAccount.Balance = 400;
            myBankAccount.Deposit(200);
            myBankAccount.Withdraw(800);
        }

    }
}*/




/*if (numberOfPunches == 0 || numberOfPunches < 0)
{
    Console.WriteLine("You dont wanna be punched! Wise person!");
}

else if (numberOfPunches > 0)
{
    while (numberOfPunches != 0)
    {
        Console.WriteLine($"Punch#{numberOfPunches}");
        numberOfPunches--;
    }
}
*/

/*do
{
    Console.WriteLine("You dont wanna be punched! Wise person!");
}while(numberOfPunches <= 0);

do
{
    Console.WriteLine("Punch #" + numberOfPunches);
    numberOfPunches--;
}while (numberOfPunches > 0);*/

/*string[] punchType = {"Jab", "Hook", "Kick","Uppercut","Overhand"};

int health = 10;
Random random = new Random();

string GetRandomPunch()
{
    return punchType[random.Next(0, punchType.Length)];
}

for (int i = 1; i <= numberOfPunches; i++)
{
    if(i%10 == 0)
    {
        Console.WriteLine($"{GetRandomPunch()}. KO hit! You are getting punched so hard that you are knocked out!");
        break;
    }
    
    else if (i % 5 == 0 && health > 0)
    {
        Console.WriteLine($"{GetRandomPunch()}. Critical hit! You are getting punched real hard!");
        health -= 10;
        Console.WriteLine($"Your health is now {health}");
    }
    else if (health > 0)
    {
        Console.WriteLine($"{GetRandomPunch()}");
        health -= 5;
        Console.WriteLine($"Your health is now {health}");
    }
    else if (health <= 0)
    {
        Console.WriteLine("You are dead!");
        break;
    }
}*/
Fighter enemy = null;
float health = 100f;

Console.WriteLine("How many times you wanna be punched?");

int numberOfPunches = int.Parse(Console.ReadLine());
Console.WriteLine("By whom you wanna be punched? 1 = boxer, 2 = karatekid");
string fighter = Console.ReadLine();


if (fighter == "1")
{
    enemy = new Boxer();
}
else if (fighter == "2")
{
    enemy = new KarateKid();
}
else
{
    Console.WriteLine("Invalid fighter");
}
;
Random random = new Random();
string GetRandomPunch()
{
    return enemy.MyStyle.listOfStrikes[random.Next(0, enemy.MyStyle.listOfStrikes.Length)];
}

for (int i = 1; i <= numberOfPunches; i++)
{
    Console.WriteLine($"{enemy.MyStyle.fightStyleName} guy is hitting you with {GetRandomPunch()} you taking {Math.Round(enemy.AttackPower, 1, MidpointRounding.AwayFromZero)} amount of damage");
    health -= enemy.AttackPower;
    if (health <= 0)
    {
        break;
    }
}
