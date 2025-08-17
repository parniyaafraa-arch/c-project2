namespace c_project2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            Console.WriteLine("enter number");
            num1 = int.Parse(Console.ReadLine());

            int num2;
            Console.WriteLine("enter number");
            num2 = int.Parse(Console.ReadLine());

            if (num2 == 0)
            {
                Console.WriteLine("taghsim bar sefr emcan pazir nist");
            }
            else if (num1 % num2 == 0)
            {
                Console.WriteLine($"{num1} bar {num2} bakhsh pazir ast");
                int remainder = num1 % num2;
				Console.WriteLine($"{remainder} remainder");
			}
            else 
            {
                Console.WriteLine($"{num1} bar {num2} bakhsh pazir nist");
            }

            if (num1 % 2 == 0)
            {
                Console.WriteLine($"{num1} is an even");
            }
            else
            {
				Console.WriteLine($"{num1} is an odd");
			}





        }
    }
}
