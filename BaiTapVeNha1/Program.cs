using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapVeNha1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CongHaiSo();
            HoanDoiGiaTriCuaHaiBien();
            NhanHaiSoThuc();
            ChuyenDoiTuFeetSangMet();
            ChuyenDoiNhietDoTuDoCSangDoF();
            ChuyenDoiNhietDoTuDoFSangDoC();
            ChuyenDoiKieuDuLieu();
            InGiaTriASCLL();
            TinhDienTichHinhTron();
            TinhDienTichHinhVuong();
            ChuyenDoiSoNgay();








        }
        static void CongHaiSo()
        {
            Console.Write("Nhap so a: ");
            float soA;
            while (!float.TryParse(Console.ReadLine(), out soA))
            { Console.WriteLine("Vui long nhap so hop le: "); }
            Console.Write("Nhap so B: ");
            float soB;
            while (!float.TryParse(Console.ReadLine(), out soB))
            { Console.WriteLine("Vui long nhap so hop le"); }

            Console.WriteLine("Tong la: " + (soA + soB));
            Console.ReadKey();
        }
        static void HoanDoiGiaTriCuaHaiBien()
        { Console.Write("Vui long nhap so a: ");
            float soA;
            while (!float.TryParse(Console.ReadLine(), out soA))
            { Console.WriteLine("Vui long nhap lai so hop le: "); }
            Console.Write("Vui long nhap so b: ");
            float soB;
            while (!float.TryParse(Console.ReadLine(), out soB))
            { Console.WriteLine("Vui long nhap so hop le: "); }
            Console.WriteLine("soA: " + soB);
            Console.WriteLine("soB: " + soA);
            Console.ReadKey();
        }
        static void NhanHaiSoThuc()
        {
            Console.Write("Nhap so a: ");
            int soA;
            while (!int.TryParse(Console.ReadLine(), out soA))
            { Console.WriteLine("Vui long nhap so hop le: "); }
            Console.Write("Nhap so b: ");
            int soB;
            while (!int.TryParse(Console.ReadLine(), out soB))
            { Console.WriteLine("Vui long nhap so hop le: "); }
            Console.WriteLine("Tich hai so la: " + (soA * soB));
            Console.ReadKey();
        }
        static void ChuyenDoiTuFeetSangMet()

        { 
           
            Console.Write($"Vui long nhap so: ");
            int so = int.Parse(Console.ReadLine());
            Console.WriteLine($" gia tri la {so} feet");
            Console.WriteLine($"Gia tri moi la {so*0.3048} met");
            Console.ReadKey();

        }
        static void ChuyenDoiNhietDoTuDoCSangDoF()
        {
            Console.Write("Vui long nhap nhiet do: ");
            float so = float.Parse(Console.ReadLine());
            Console.WriteLine($"Nhiet do cua ban la: {so * 5/9 + 32} do F");
            Console.ReadKey();

        }
        static void ChuyenDoiNhietDoTuDoFSangDoC()
        {
            Console.Write("Vui long nhap nhiet do: ");
            float so = float.Parse(Console.ReadLine());
            Console.WriteLine($"Nhiet do cua ban la: {(so - 32) * 5/9} do C");
            Console.ReadKey();
        }
        static void ChuyenDoiKieuDuLieu()
        {
            Console.WriteLine("Kích thước (số byte) của các kiểu dữ liệu:");
            Console.WriteLine($"bool: {sizeof(bool)} byte");
            Console.WriteLine($"byte: {sizeof(byte)} byte");
            Console.WriteLine($"sbyte: {sizeof(sbyte)} byte");
            Console.WriteLine($"short: {sizeof(short)} byte");
            Console.WriteLine($"ushort: {sizeof(ushort)} byte");
            Console.WriteLine($"int: {sizeof(int)} byte");
            Console.WriteLine($"uint: {sizeof(uint)} byte");
            Console.WriteLine($"long: {sizeof(long)} byte");
            Console.WriteLine($"ulong: {sizeof(ulong)} byte");
            Console.WriteLine($"float: {sizeof(float)} byte");
            Console.WriteLine($"double: {sizeof(double)} byte");
            Console.WriteLine($"decimal: {sizeof(decimal)} byte");
            Console.WriteLine($"char: {sizeof(char)} byte");
            Console.ReadKey();
        }
        static void InGiaTriASCLL()
        {
            Console.Write("Nhap mot ki tu: ");
            char kt = Console.ReadKey().KeyChar;
            Console.WriteLine($"Gia tri ASCLL la : {(int)kt}");
            Console.ReadKey();
        }
        static void TinhDienTichHinhTron()
        {
            Console.Write("Ban kinh hinh tron la: ");
            float r = float.Parse(Console.ReadLine());
            Console.WriteLine($"Dien tich hinh tron la: {3.14 * r * r}");
            Console.ReadKey();
        }
        static void TinhDienTichHinhVuong()
        {
            Console.Write("Vui long nhap canh hinh vuong: ");
            float v = float.Parse(Console.ReadLine());
            Console.WriteLine($"Dien tich hinh vuong la: {v * v}");
            Console.ReadKey();
        }
        static void ChuyenDoiSoNgay()
        {
            Console.WriteLine("Hay nhap so ngay muon tinh");
            int n = int.Parse(Console.ReadLine());
            int s = n;
            int ngay,thang,nam,nams = 0;
            nam= n / 365; // so nam
            nams = n % 365;
            thang = nams / 30; // vidu 368 = 365+ 3 => 3/30  
            ngay = nams % 30; // 368 
            Console.WriteLine($"{s} ngay co {nam} nam,{thang} thang,{ngay} ngay");
            Console.ReadKey();

        }

    }   
                 
                

           
                

    
}
