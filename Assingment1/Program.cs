Console.WriteLine("enter the positive number");
short num = Convert.ToInt16(Console.ReadLine());
if (num < 0)
{
    Console.WriteLine(" try enter the positive number");
}
else
{

    for (int i = 1; i <= num; i++)
    {

        for (int j = 1; j <= 12; j++)
        {
            
            Console.WriteLine($"{i} x {j} = {j * i}");

           
        }
        Console.WriteLine("---------------------------------");
    }
}