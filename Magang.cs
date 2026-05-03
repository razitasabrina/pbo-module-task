using System;

namespace SistemKaryawan
{
    public class Magang : Kontrak
    {
        public void Belajar()
        {
            Console.WriteLine(Nama + " sedang belajar");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " (Magang) belajar sambil bekerja");
        }
    }
}

