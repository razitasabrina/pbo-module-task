using System;

namespace SistemKaryawan
{
    public class Kontrak : Karyawan
    {
        public int Durasi { get; set; }

        public void CekKontrak()
        {
            Console.WriteLine("Durasi kontrak: " + Durasi + " bulan");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " (Kontrak) bekerja sementara");
        }
    }
}

