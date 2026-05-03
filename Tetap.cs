using System;

namespace SistemKaryawan
{
    public class Tetap : Karyawan
    {
        public double Tunjangan { get; set; }

        public double HitungGajiTotal()
        {
            return Gaji + Tunjangan;
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " (Karyawan Tetap) sedang bekerja");
        }
    }
}

