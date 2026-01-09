using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        string num1 = Console.ReadLine();

        Console.Write("Введите второе число: ");
        string num2 = Console.ReadLine();

        string result = "";
        int carry = 0;

        int i = num1.Length - 1;
        int j = num2.Length - 1;

        while (i >= 0 || j >= 0)
        {
            int digit1 = 0;
            int digit2 = 0;

            if (i >= 0)
                digit1 = num1[i] - '0';
            if (j >= 0)
                digit2 = num2[j] - '0';

            int sum = digit1 + digit2 + carry;

            if (sum >= 10)
            {
                carry = 1;
                sum = sum - 10;
            }
            else
            {
                carry = 0;
            }

            result = sum.ToString() + result;

            i--;
            j--;
        }

        if (carry == 1)
            result = "1" + result;

        Console.WriteLine("Результат: " + result);
    }
}
