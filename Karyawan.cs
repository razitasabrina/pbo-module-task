using System;

namespace SistemKaryawan
{
    public class Karyawan
    {
        public string Nama { get; set; }
        public double Gaji { get; set; }

        public virtual void Kerja()
        {
            Console.WriteLine(Nama + " sedang bekerja");
        }

        public void InfoKaryawan()
        {
            Console.WriteLine("Nama: " + Nama + ", Gaji: " + Gaji);
        }
    }
}

