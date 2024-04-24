namespace MyProjekt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("geben sie zwei zahlen ein:");
            int num1=Convert.ToInt32(Console.ReadLine());
            int num2=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("was Wollen sie tun?(A=Addition;S=Subtraction;M=Multiplication;D=Division");
            char op = Convert.ToChar(Console.ReadLine());
            switch (op)
            {
                case 'A': Add(num1 , num2); break;
                case 'S': Sub(num1 , num2); break;
                case 'M': Mul(num1 , num2); break;
                case 'D': Div(num1 , num2); break;
            }
        }
        static int Add(int num1, int num2)
        {
            return num1 + num2;
        }
        static int Sub(int num1, int num2)
        {
            return num1 - num2;
        }
        static int Mul(int num1, int num2)
        {
            return num1 * num2;
        }
        static int Div(int num1, int num2)
        {
            return num1 / num2;
        }
    }
}