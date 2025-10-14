using System;

namespace BTTH1_BT6
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1) Nhap kich thuoc ma tran
            int n = ReadPositiveInt("Nhap so dong n (>0): ");
            int m = ReadPositiveInt("Nhap so cot m (>0): ");

            // 2) Tao ma tran ngau nhien
            int[,] matrix = CreateRandomMatrix(n, m, -100, 100);

            // 3) Xuat ma tran
            Console.WriteLine("\n=== Ma tran ban dau ===");
            PrintMatrix(matrix);

            // 4) Tim phan tu lon nhat va nho nhat
            FindMinMax(matrix, out int min, out int max);
            Console.WriteLine($"\nPhan tu nho nhat: {min}");
            Console.WriteLine($"Phan tu lon nhat: {max}");

            // 5) Tim dong co tong lon nhat
            int bestRow = FindRowWithMaxSum(matrix);
            Console.WriteLine($"\nDong co tong lon nhat la dong {bestRow + 1}");

            // 6) Tinh tong cac phan tu khong phai la so nguyen to
            Console.WriteLine($"Tong cac phan tu khong phai la so nguyen to: {SumNonPrimes(matrix)}");

            // 7) Xoa dong thu k
            int k = ReadPositiveInt("\nNhap chi so dong can xoa (1-based): ") - 1;
            if (k < 0 || k >= matrix.GetLength(0))
                Console.WriteLine("Dong khong hop le! Khong the xoa.");
            else
            {
                matrix = DeleteRow(matrix, k);
                Console.WriteLine($"\nMa tran sau khi xoa dong {k + 1}:");
                PrintMatrix(matrix);
            }

            // 8) Xoa cot chua phan tu lon nhat
            matrix = DeleteColumnWithMax(matrix);
            Console.WriteLine("\nMa tran sau khi xoa cot chua phan tu lon nhat:");
            PrintMatrix(matrix);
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

                if (!int.TryParse(input, out n))
                {
                    Console.WriteLine("Gia tri khong hop le! Vui long nhap so nguyen duong.\n");
                }
                else if (n <= 0)
                {
                    Console.WriteLine("Gia tri phai lon hon 0!\n");
                }
                else
                {
                    valid = true;
                }

            } while (!valid);

            return n;
        }

        // Tao ma tran ngau nhien
        static int[,] CreateRandomMatrix(int n, int m, int minVal, int maxVal)
        {
            Random rnd = new Random();
            int[,] mat = new int[n, m];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    mat[i, j] = rnd.Next(minVal, maxVal + 1);
            return mat;
        }

        // Xuat ma tran
        static void PrintMatrix(int[,] mat)
        {
            int n = mat.GetLength(0);
            int m = mat.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write($"{mat[i, j],6}");
                Console.WriteLine();
            }
        }

        // Tim phan tu lon nhat va nho nhat
        static void FindMinMax(int[,] mat, out int min, out int max)
        {
            min = max = mat[0, 0];
            foreach (int x in mat)
            {
                if (x < min) min = x;
                if (x > max) max = x;
            }
        }

        // Tim dong co tong lon nhat
        static int FindRowWithMaxSum(int[,] mat)
        {
            int n = mat.GetLength(0);
            int m = mat.GetLength(1);
            int maxSum = int.MinValue;
            int bestRow = 0;

            for (int i = 0; i < n; i++)
            {
                int sum = 0;
                for (int j = 0; j < m; j++)
                    sum += mat[i, j];

                if (sum > maxSum)
                {
                    maxSum = sum;
                    bestRow = i;
                }
            }
            return bestRow;
        }

        // Kiem tra so nguyen to
        static bool IsPrime(int x)
        {
            if (x < 2) return false;
            if (x == 2) return true;
            if (x % 2 == 0) return false;
            int limit = (int)Math.Sqrt(x);
            for (int i = 3; i <= limit; i += 2)
                if (x % i == 0) return false;
            return true;
        }

        // Tinh tong cac phan tu khong phai la so nguyen to
        static int SumNonPrimes(int[,] mat)
        {
            int sum = 0;
            foreach (int x in mat)
                if (!IsPrime(x)) sum += x;
            return sum;
        }

        // Xoa dong thu k
        static int[,] DeleteRow(int[,] mat, int k)
        {
            int n = mat.GetLength(0);
            int m = mat.GetLength(1);
            int[,] result = new int[n - 1, m];
            int r = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == k) continue;
                for (int j = 0; j < m; j++)
                    result[r, j] = mat[i, j];
                r++;
            }
            return result;
        }

        // Xoa cot chua phan tu lon nhat
        static int[,] DeleteColumnWithMax(int[,] mat)
        {
            int n = mat.GetLength(0);
            int m = mat.GetLength(1);

            // Tim vi tri phan tu lon nhat
            int max = mat[0, 0];
            int maxCol = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (mat[i, j] > max)
                    {
                        max = mat[i, j];
                        maxCol = j;
                    }

            // Tao ma tran moi bo cot maxCol
            int[,] result = new int[n, m - 1];
            for (int i = 0; i < n; i++)
            {
                int c = 0;
                for (int j = 0; j < m; j++)
                {
                    if (j == maxCol) continue;
                    result[i, c++] = mat[i, j];
                }
            }
            return result;
        }
    }
}
