using System;

namespace SistemKaryawan
{
    public class Freelancer : Kontrak
    {
        public void AmbilProyek()
        {
            Console.WriteLine(Nama + " mengambil proyek");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " (Freelancer) mengerjakan proyek");
        }
    }
}

