using System;

namespace BTTH1_BT5
{
    public class Program
    {
        static void Main()
        {
            // 1) Nhập ngày, tháng, năm (có kiểm tra hợp lệ)
            int day = ReadInt("Nhap ngay: ", 1, 31);
            int month = ReadInt("Nhap thang (1-12): ", 1, 12);
            int year = ReadInt("Nhap nam (>0): ", 1, int.MaxValue);

            // 2) Kiểm tra hợp lệ và tính thứ trong tuần
            if (!IsValidDate(day, month, year))
                Console.WriteLine("Ngay thang nam khong hop le!");
            else
                Console.WriteLine($"Ngay do la: {GetDayOfWeek_Zeller(day, month, year)}");
        }

        // Hàm nhập số nguyên có giới hạn
        static int ReadInt(string message, int min, int max)
        {
            int value;
            bool valid = false;

            do
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("Gia tri khong hop le! Vui long nhap so nguyen.\n");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine($"Gia tri khong hop le! Vui long nhap trong khoang [{min}, {max}].\n");
                }
                else
                {
                    valid = true;
                }

            } while (!valid);

            return value;
        }

        // Kiểm tra năm nhuận
        static bool IsLeapYear(int year)
        {
            if (year % 400 == 0) return true;
            else if (year % 4 == 0 && year % 100 != 0) return true;
            return false;
        }

        // Trả về số ngày trong tháng
        static int DaysInMonth(int month, int year)
        {
            switch (month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return 31;
                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;
                case 2:
                    return IsLeapYear(year) ? 29 : 28;
                default:
                    return 0;
            }
        }

        // Kiểm tra tính hợp lệ của ngày, tháng, năm
        static bool IsValidDate(int day, int month, int year)
        {
            if (month < 1 || month > 12 || day < 1 || year < 1)
                return false;

            return day <= DaysInMonth(month, year);
        }

        // Tính thứ trong tuần theo công thức Zeller
        static string GetDayOfWeek_Zeller(int day, int month, int year)
        {
            if (month == 1)
            {
                month = 13;
                year--;
            }
            else if (month == 2)
            {
                month = 14;
                year--;
            }

            int q = day;
            int m = month;
            int K = year % 100;
            int J = year / 100;

            int h = (q + (13 * (m + 1)) / 5 + K + (K / 4) + (J / 4) + 5 * J) % 7;

            switch (h)
            {
                case 0: return "Thu bay";
                case 1: return "Chu nhat";
                case 2: return "Thu hai";
                case 3: return "Thu ba";
                case 4: return "Thu tu";
                case 5: return "Thu nam";
                case 6: return "Thu sau";
                default: return "Khong xac dinh";
            }
        }
    }
}
