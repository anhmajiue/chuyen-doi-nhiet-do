namespace Chuyendoinhietdo
{
    internal class Program
    {
        static void Main()
        {
            double DoC;
            double DoF;
            int luaChon;
            do
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("Chương trình chuyển đổi nhiệt độ");
                Console.WriteLine("1. Chuyển đổi từ độ C sang độ F");
                Console.WriteLine("2. Chuyển đổi từ độ F sang độ C");
                Console.WriteLine("0. Thoát");
                Console.Write("Mời bạn chọn chức năng: ");
                luaChon = Convert.ToInt32(Console.ReadLine());
                switch (luaChon)
                {
                    case 1:
                        Console.Write("Nhập vào độ C: ");
                        if (!double.TryParse(Console.ReadLine(), out DoC))
                        {
                            Console.WriteLine("Giá trị nhập vào không hợp lệ. Vui lòng nhập một số thực.");
                            break;
                        }
                        Console.WriteLine($"{DoC} độ C = {DoCsangF(DoC)} độ F");
                        break;
                    case 2:
                        Console.Write("Nhập vào độ F: ");
                        if (!double.TryParse(Console.ReadLine(), out DoF))
                        {
                            Console.WriteLine("Giá trị nhập vào không hợp lệ. Vui lòng nhập một số thực.");
                            break;
                        }
                        Console.WriteLine($"{DoF} độ F = {DoFsangC(DoF)} độ C");
                        break;
                    case 0:
                        Console.WriteLine("Thoát chương trình.");
                        break;
                }
            }
            while (luaChon != 0);
        }

        public static double DoCsangF(double celsius)
        {
            double DoF = (celsius * 9 / 5) + 32;
            return DoF;
        }
        public static double DoFsangC(double fahrenheit)
        {
            double DoC = (fahrenheit - 32) * 5 / 9;
            return DoC;
        }
    }
}
        
    

