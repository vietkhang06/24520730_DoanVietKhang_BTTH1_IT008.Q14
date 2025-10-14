using System;

namespace BTTH1_BT3
{
    public class Program
    {
        static void Main()
        {
            // 1) Nhap ngay, thang, nam
            int ngay = ReadInt("Nhap ngay: ");
            int thang = ReadInt("Nhap thang: ");
            int nam = ReadInt("Nhap nam: ");

            // 2) Kiem tra tinh hop le cua ngay, thang, nam
            if (CheckDateValid(ngay, thang, nam))
                Console.WriteLine("Ngay thang hop le!");
            else
                Console.WriteLine("Ngay thang khong hop le!");
        }

        // Ham doc so nguyen co kiem tra hop le
        static int ReadInt(string message)
        {
            int value;
            bool valid = false;

            do
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("Gia tri khong hop le! Vui long nhap lai.\n");
                }
                else
                {
                    valid = true;
                }

            } while (!valid);

            return value;
        }

        // Kiem tra nam nhuan
        static bool IsLeapYear(int nam)
        {
            if (nam < 0) return false;
            if (nam % 400 == 0) return true;
            else if (nam % 4 == 0 && nam % 100 != 0) return true;
            return false;
        }

        // Kiem tra tinh hop le cua ngay, thang, nam
        static bool CheckDateValid(int ngay, int thang, int nam)
        {
            if (thang < 1 || thang > 12 || ngay < 1 || nam < 1) return false;

            switch (thang)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return ngay <= 31;

                case 2:
                    return ngay <= (IsLeapYear(nam) ? 29 : 28);

                case 4:
                case 6:
                case 9:
                case 11:
                    return ngay <= 30;

                default:
                    return false;
            }
        }
    }
}
