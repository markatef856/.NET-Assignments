using MemeberClass;

void DisplayMemberInfo(Member member)
{
    Console.WriteLine("\n=====Member Data=====");
    Console.WriteLine($"ID: {member.Id}");
    Console.WriteLine($"Name: {member.Name}");
    Console.WriteLine($"Age: {member.Age}");
    Console.WriteLine($"Gender: {member.Gender}");
    Console.WriteLine($"Membership Type: {member.MembershipType}");
    Console.WriteLine($"Membership Price: {member.MembershipPrice}");
}
string isContinue = "y";
while (isContinue == "y")
{
    Member member = new Member();

    Console.WriteLine("Member Information:");

    do
    {
        Console.Write("ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("Invalid input. Please enter a positive integer for ID.");
            continue;
        }
        member.Id = id;
    }
    while (member.Id <= 0);

    Console.WriteLine("-----------------------------------------------");




    do
    {
        Console.Write("Name: ");
        member.Name = Console.ReadLine();
        if (string.IsNullOrEmpty(member.Name))
        {
            Console.WriteLine("Invalid input. Please enter a valid name.");
        }
    }
    while (string.IsNullOrEmpty(member.Name));
    Console.WriteLine("-----------------------------------------------");


    do
    {
        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age) || age < 16 || age > 50)
        {
            Console.WriteLine("Invalid input. Please enter a valid Age between 16 and 50.");
            continue;
        }
        member.Age = age;
    }
    while (member.Age < 16 || member.Age > 50);
    Console.WriteLine("-----------------------------------------------");
    do
    {
        Console.Write("Member Gender :\n 1-Male\n 2-Female\nchoice:");

        if (int.TryParse(Console.ReadLine(), out int choice) && (choice == 1 || choice == 2))
        {
            member.Gender = (MemberGender)choice;
            break;
        }

        Console.WriteLine("Invalid input. Please enter 1 for Male or 2 for Female.");

    } while (true);

    Console.WriteLine("-----------------------------------------------");

    do
    {
        Console.Write("Membership Type:\n 1-Standard\n 2-Premium\nchoice: ");
        if (int.TryParse(Console.ReadLine(), out int choice) && (choice == 1 || choice == 2))
        {
            member.MembershipType = (MembershipType)choice;
            if (member.MembershipType == MembershipType.Standard)
                member.MembershipPrice = 500;
            else
                member.MembershipPrice = 700;
            break;
        }
        Console.WriteLine("Invalid input. Please enter 1 for Standard or 2 for Premium.");
    } while (true);
    DisplayMemberInfo(member);
    Console.Write("Add another member? (y/n): ");
    isContinue = Console.ReadLine();         
}






