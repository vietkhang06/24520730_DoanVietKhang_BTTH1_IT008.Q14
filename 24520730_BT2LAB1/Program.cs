using System;

namespace BTTH1_BT2
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1) Nhap n
            int n = ReadPositiveInt("Nhap so nguyen duong n: ");

            // 2) Tinh tong cac so nguyen to nho hon n
            int sum = SumPrimesLessThan(n);

            // 3) Xuat ket qua
            Console.WriteLine($"Tong cac so nguyen to nho hon {n}: {sum}");
        }

        // Doc so nguyen duong
        static int ReadPositiveInt(string message)
        {
            int n;
            bool valid = false;
            do
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out n) || n <= 0)
                {
                    Console.WriteLine("Sai n! Vui long nhap lai.\n");
                }
                else
                {
                    valid = true;
                }

            } while (!valid);

            return n;
        }

        // Kiem tra so nguyen to
        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int i = 3; i * i <= n; i += 2)
                if (n % i == 0) return false;

            return true;
        }

        // Tinh tong cac so nguyen to nho hon n
        static int SumPrimesLessThan(int n)
        {
            int sum = 0;
            for (int i = 2; i < n; i++)
                if (IsPrime(i))
                    sum += i;
            return sum;
        }
    }
}
