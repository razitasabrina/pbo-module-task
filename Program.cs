using System;

namespace SistemKaryawan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Perusahaan p = new Perusahaan();

            Manager m = new Manager { Nama = "Agus", Gaji = 5000000, Tunjangan = 2000000 };
            Staff s = new Staff { Nama = "Ani", Gaji = 3000000, Tunjangan = 1000000 };
            Magang mg = new Magang { Nama = "Budi", Gaji = 1000000, Durasi = 6 };
            Freelancer f = new Freelancer { Nama = "Rachel", Gaji = 2000000, Durasi = 3 };

            p.TambahKaryawan(m);
            p.TambahKaryawan(s);
            p.TambahKaryawan(mg);
            p.TambahKaryawan(f);

            Console.WriteLine("=== Daftar Karyawan ===");
            p.DaftarKaryawan();

            Console.WriteLine("\n=== Method Khusus ===");
            m.Memimpin();
            mg.Belajar();

            Console.WriteLine("\n=== Polymorphism ===");
            Karyawan k = s;
            k.Kerja();
        }
    }
}
