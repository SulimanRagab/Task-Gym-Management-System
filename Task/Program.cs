using Task;
Member Mem01 = new Member();
bool isparsedid;
do
{
    Console.Write("Enter yor id: ");
    isparsedid = int.TryParse(Console.ReadLine(), out Mem01.id);
    if (!isparsedid || Mem01.id <= 0)
    {
        Console.WriteLine("Please enter a valid number, at least 1.");
    }
    else
    {
        Console.WriteLine("ok");
    }
} while (!isparsedid || Mem01.id <= 0);
Console.WriteLine("-------------------");
do
{
    Console.Write("Enter yor Name: ");
    Mem01.name = Console.ReadLine();
    if (string.IsNullOrEmpty(Mem01.name))
    {
        Console.WriteLine("The name is empty !!");
    }
    else
    {
        Console.WriteLine("ok");
    }
}
while (string.IsNullOrEmpty(Mem01.name));

Console.WriteLine("-------------------");

bool isparsedage;
do
{
    Console.Write("Enter yor age: ");
    isparsedage = int.TryParse(Console.ReadLine(), out Mem01.age);
    if (!isparsedage)
    {
        Console.WriteLine("Please enter a valid number");
    }
    else if (Mem01.age < 16 || Mem01.age > 50)
    {
        Console.WriteLine("The specified age range is 16 to 50.");
    }
} while (!isparsedage || Mem01.age <= 0 || Mem01.age < 16 || Mem01.age > 50);
Console.WriteLine("-------------------");

bool parsedGender;
do
{
    Console.Write("Choose Gender : \n 1. Male \n 2. Female \n Choice : ");
    parsedGender = Enum.TryParse(Console.ReadLine(), out Mem01.Gender);
} while (!parsedGender || !Enum.IsDefined(Mem01.Gender));
Console.WriteLine("-------------------");
bool parsedMembership;
do
{
    Console.Write("Choose MembershipType : \n 1. Standard \n 2. Premium \n Choice : ");
    parsedMembership = Enum.TryParse(Console.ReadLine(), out Mem01.MembershipType);
} while (!parsedMembership || !Enum.IsDefined(Mem01.MembershipType));

switch (Mem01.MembershipType)
{
    case MembershipType.Standard:
        Mem01.MembershipPrice = 500;
        break;
    case MembershipType.Premium:
        Mem01.MembershipPrice = 700;
        break;
    default:
        Console.WriteLine("invled MembershipPrice");
        break;
}
Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("=======^^ Member Data ^^========");
Console.WriteLine($"id: {Mem01.id}");
Console.WriteLine($"Name: {Mem01.name}");
Console.WriteLine($"Age: {Mem01.age}");
Console.WriteLine($"Gender: {Mem01.Gender}");
Console.WriteLine($"shipType: {Mem01.MembershipType}");
Console.WriteLine($"price: {Mem01.MembershipPrice}");
Console.ReadLine();