using System;

namespace BTTH1_BT4
{
    public class Program
    {
        static void Main()
        {
            // 1) Nhập tháng và năm (có kiểm tra hợp lệ)
            int month = ReadMonth("Nhap thang (1-12): ");
            int year = ReadYear("Nhap nam (>0): ");

            // 2) Tính số ngày trong tháng
            int days = DaysInMonth(month, year);

            // 3) Xuất kết quả
            Console.WriteLine($"So ngay trong thang {month}/{year} la: {days}");
        }

        // Hàm đọc tháng hợp lệ (1-12)
        static int ReadMonth(string message)
        {
            int value;
            bool valid = false;

            do
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out value) || value < 1 || value > 12)
                {
                    Console.WriteLine("Thang khong hop le! Vui long nhap lai (1–12).\n");
                }
                else
                {
                    valid = true;
                }

            } while (!valid);

            return value;
        }

        // Hàm đọc năm hợp lệ (>0)
        static int ReadYear(string message)
        {
            int value;
            bool valid = false;

            do
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out value) || value <= 0)
                {
                    Console.WriteLine("Nam khong hop le! Vui long nhap lai (>0).\n");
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

        // Trả về số ngày trong tháng tương ứng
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
                case 2:
                    return IsLeapYear(year) ? 29 : 28;
                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;
                default:
                    return 0; // Không xảy ra do đã kiểm tra trước
            }
        }
    }
}
