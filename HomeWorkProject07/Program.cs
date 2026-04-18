using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Bài 1: In dãy số cơ bản
        Console.WriteLine("--- Bài 1: In dãy số cơ bản ---");
        Console.Write("Nhập vào một số nguyên dương n: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            int i = 1;
            Console.WriteLine($"Dãy số từ 1 đến {n} là:");
            while (i <= n)
            {
                Console.Write(i + " ");
                i++;
            }
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Vui lòng nhập một số nguyên dương hợp lệ.");
        }

        // Bài 2: Tính tổng các số chẵn trong khoảng từ 1 đến 100
        Console.WriteLine("\n--- Bài 2: Tính tổng các số chẵn từ 1 đến 100 ---");
        int sum = 0; // Khởi tạo sum = 0
        int j = 2;   // Khởi tạo i = 2 (sử dụng j hoặc i tùy ý, ở đây tôi dùng j để không trùng với i ở trên nếu khai báo lại)
        
        while (j <= 100)
        {
            sum += j; // Cộng j vào sum
            j += 2;   // Tăng j lên 2 đơn vị
        }
        
        Console.WriteLine($"Tổng các số chẵn trong khoảng từ 1 đến 100 là: {sum}");

        // Bài 3: Ép buộc nhập đúng dữ liệu
        Console.WriteLine("\n--- Bài 3: Ép buộc nhập đúng dữ liệu ---");
        double diem;
        do
        {
            Console.Write("Nhập vào điểm (từ 0 đến 10): ");
            string input = Console.ReadLine() ?? "";
            if (!double.TryParse(input, out diem))
            {
                diem = -1; // Đặt giá trị không hợp lệ để lặp lại nếu nhập không phải số
            }

            if (diem < 0 || diem > 10)
            {
                Console.WriteLine("Điểm không hợp lệ! Vui lòng nhập lại.");
            }
        } while (diem < 0 || diem > 10);

        Console.WriteLine($"Điểm bạn đã nhập là: {diem}");

        // Bài 4: Đếm số lượng chữ số
        Console.WriteLine("\n--- Bài 4: Đếm số lượng chữ số ---");
        Console.Write("Nhập vào một số nguyên dương n: ");
        if (long.TryParse(Console.ReadLine(), out long number4) && number4 >= 0)
        {
            long temp = number4;
            int count = 0;

            if (temp == 0)
            {
                count = 1;
            }
            else
            {
                while (temp > 0)
                {
                    temp = temp / 10; // Chia lấy nguyên cho 10
                    count++;          // Tăng biến đếm
                }
            }
            Console.WriteLine($"Số {number4} có {count} chữ số.");
        }
        else
        {
            Console.WriteLine("Vui lòng nhập một số nguyên dương hợp lệ.");
        }
        
        // Bài 5: Số đảo ngược
        Console.WriteLine("\n--- Bài 5: Số đảo ngược ---");
        Console.Write("Nhập vào một số nguyên dương để đảo ngược: ");
        if (long.TryParse(Console.ReadLine(), out long number5) && number5 >= 0)
        {
            long temp = number5;
            long reversed = 0;
            
            while (temp > 0)
            {
                long remainder = temp % 10;
                reversed = reversed * 10 + remainder;
                temp /= 10;
            }
            
            // Trường hợp số 0 thì reversed vẫn là 0
            Console.WriteLine($"Số đảo ngược của {number5} là: {reversed}");
        }

        // Bài 6: Trò chơi đoán số (Guess the Number)
        Console.WriteLine("\n--- Bài 6: Trò chơi đoán số ---");
        Random rand = new Random();
        int targetNumber = rand.Next(1, 101); // Tạo số ngẫu nhiên từ 1 đến 100
        int guess;

        Console.WriteLine("Tôi đã chọn một số từ 1 đến 100. Hãy thử đoán xem!");
        do
        {
            Console.Write("Nhập số dự đoán của bạn: ");
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out guess))
            {
                if (guess < targetNumber)
                {
                    Console.WriteLine("Quá thấp!");
                }
                else if (guess > targetNumber)
                {
                    Console.WriteLine("Quá cao!");
                }
                else
                {
                    Console.WriteLine($"Chúc mừng! Bạn đã đoán đúng số {targetNumber}.");
                }
            }
            else
            {
                Console.WriteLine("Vui lòng nhập một số nguyên hợp lệ.");
            }
        } while (guess != targetNumber);

        // Bài 7: Tìm Ước chung lớn nhất (UCLN)
        Console.WriteLine("\n--- Bài 7: Tìm Ước chung lớn nhất (UCLN) ---");
        Console.Write("Nhập số nguyên dương a: ");
        string inputA = Console.ReadLine() ?? "";
        Console.Write("Nhập số nguyên dương b: ");
        string inputB = Console.ReadLine() ?? "";

        if (int.TryParse(inputA, out int a) && int.TryParse(inputB, out int b) && a > 0 && b > 0)
        {
            int originalA = a;
            int originalB = b;

            while (a != b)
            {
                if (a > b)
                    a = a - b;
                else
                    b = b - a;
            }

            Console.WriteLine($"Ước chung lớn nhất của {originalA} và {originalB} là: {a}");
        }
        else
        {
            Console.WriteLine("Vui lòng nhập hai số nguyên dương hợp lệ.");
        }

        // Bài 8: Phân tích ra thừa số nguyên tố
        Console.WriteLine("\n--- Bài 8: Phân tích ra thừa số nguyên tố ---");
        Console.Write("Nhập vào số nguyên dương n (n > 1): ");
        if (int.TryParse(Console.ReadLine() ?? "", out int n8) && n8 > 1)
        {
            int tempN = n8;
            int i = 2;
            Console.Write($"{n8} = ");
            bool first = true;

            while (tempN > 1)
            {
                if (tempN % i == 0)
                {
                    if (!first)
                    {
                        Console.Write(" x ");
                    }
                    Console.Write(i);
                    tempN /= i;
                    first = false;
                }
                else
                {
                    i++;
                }
            }
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Vui lòng nhập một số nguyên dương n > 1.");
        }

        // Bài 9: Dãy Fibonacci có giới hạn
        Console.WriteLine("\n--- Bài 9: Dãy Fibonacci có giới hạn ---");
        Console.Write("Nhập vào số Max: ");
        if (long.TryParse(Console.ReadLine() ?? "", out long max) && max >= 0)
        {
            long soThuNhat = 0;
            long soThuHai = 1;

            Console.WriteLine($"Dãy Fibonacci không vượt quá {max} là:");
            Console.Write(soThuNhat); // Luôn in số đầu tiên là 0

            if (max >= 1)
            {
                Console.Write(", " + soThuHai);

                long soTiepTheo = soThuNhat + soThuHai;
                while (soTiepTheo <= max)
                {
                    Console.Write(", " + soTiepTheo);
                    soThuNhat = soThuHai;
                    soThuHai = soTiepTheo;
                    soTiepTheo = soThuNhat + soThuHai;
                }
            }
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Vui lòng nhập một số nguyên không âm (Max >= 0).");
        }

        // Bài 10: Xây dựng Menu điều hướng Console
        Console.WriteLine("\n--- Bài 10: Xây dựng Menu điều hướng Console ---");
        int luaChon;
        do
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("1. Tính diện tích hình chữ nhật");
            Console.WriteLine("2. Tính diện tích hình tròn");
            Console.WriteLine("3. Thoát");
            Console.Write("Mời bạn chọn (1-3): ");
            
            if (int.TryParse(Console.ReadLine() ?? "", out luaChon))
            {
                switch (luaChon)
                {
                    case 1:
                        Console.WriteLine("\n>> Tính diện tích hình chữ nhật");
                        Console.Write("Nhập chiều dài: ");
                        if (double.TryParse(Console.ReadLine() ?? "", out double chieuDai) && chieuDai > 0)
                        {
                            Console.Write("Nhập chiều rộng: ");
                            if (double.TryParse(Console.ReadLine() ?? "", out double chieuRong) && chieuRong > 0)
                            {
                                double dienTichHCN = chieuDai * chieuRong;
                                Console.WriteLine($"Diện tích hình chữ nhật là: {dienTichHCN}");
                            }
                            else Console.WriteLine("Chiều rộng không hợp lệ.");
                        }
                        else Console.WriteLine("Chiều dài không hợp lệ.");
                        break;

                    case 2:
                        Console.WriteLine("\n>> Tính diện tích hình tròn");
                        Console.Write("Nhập bán kính: ");
                        if (double.TryParse(Console.ReadLine() ?? "", out double banKinh) && banKinh > 0)
                        {
                            double dienTichHinhTron = Math.PI * banKinh * banKinh;
                            Console.WriteLine($"Diện tích hình tròn là: {dienTichHinhTron:F2}");
                        }
                        else Console.WriteLine("Bán kính không hợp lệ.");
                        break;

                    case 3:
                        Console.WriteLine("Đang thoát Bài 10...");
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ! Vui lòng chọn từ 1 đến 3.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Lỗi: Vui lòng nhập vào một số nguyên.");
                luaChon = 0; // Đặt giá trị mặc định để tiếp tục lặp
            }

        } while (luaChon != 3);
        
    }
}
