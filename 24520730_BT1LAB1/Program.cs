using System;

namespace BTTH1_BT1
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1) Nhap n va tao mang
            int n = ReadPositiveInt("Nhap n (>0): ");
            int[] arr = CreateRandomArray(n, -100, 100);

            // 2) In mang vua tao
            Console.WriteLine("\n=== Mang vua tao ===");
            Console.WriteLine(string.Join(" ", arr));

            // 3) Thuc hien cac chuc nang
            int sumOdd = SumOdd(arr);
            int primeCount = CountPrimes(arr);
            int minPerfectSquare = SmallestPerfectSquare(arr);

            // 4) In ket qua
            Console.WriteLine("\n=== Ket qua ===");
            Console.WriteLine($"Tong cac so le: {sumOdd}");
            Console.WriteLine($"So luong so nguyen to: {primeCount}");
            if(minPerfectSquare == -1)
                Console.WriteLine("Khong co so chinh phuong !");
            else Console.WriteLine($"So chinh phuong nho nhat: {minPerfectSquare}");
        }

        // Doc so nguyen duong hop le
        static int ReadPositiveInt(string message)
        {
            int n;
            while (true)
            {
                Console.Write(message);
                if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                {
                    Console.WriteLine("Sai n! Vui long nhap lai.\n");
                }
                else
                    break;
            }
            return n;
        }

        // Tao mang ngau nhien trong khoang [minVal, maxVal]
        static int[] CreateRandomArray(int n, int minVal, int maxVal)
        {
            Random rnd = new Random();
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = rnd.Next(minVal, maxVal + 1);
            return a;
        }

        // (a) Tinh tong cac so le
        static int SumOdd(int[] a)
        {
            int sum = 0;
            foreach (int x in a)
                if (x % 2 != 0) sum += x;
            return sum;
        }

        // Kiem tra so nguyen to
        static bool IsPrime(int x)
        {
            if (x <= 1) return false;
            if (x == 2) return true;
            if (x % 2 == 0) return false;

            int limit = (int)Math.Sqrt(x);
            for (int i = 3; i <= limit; i += 2)
                if (x % i == 0) return false;
            return true;
        }

        // (b) Dem so nguyen to
        static int CountPrimes(int[] a)
        {
            int count = 0;
            foreach (int x in a)
                if (IsPrime(x)) count++;
            return count;
        }

        // Kiem tra so chinh phuong
        static bool IsPerfectSquare(int x)
        {
            if (x < 0) return false;
            int r = (int)Math.Sqrt(x);
            return r * r == x;
        }

        // (c) Tim so chinh phuong nho nhat
        static int SmallestPerfectSquare(int[] a)
        {
            int? best = null;
            foreach (int x in a)
            {
                if (IsPerfectSquare(x))
                {
                    if (best == null || x < best.Value)
                        best = x;
                }
            }
            return best ?? -1;
        }
    }
}
