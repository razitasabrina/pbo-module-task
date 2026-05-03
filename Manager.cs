using System;

namespace SistemKaryawan
{
    public class Manager : Tetap
    {
        public void Memimpin()
        {
            Console.WriteLine(Nama + " sedang memimpin tim");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " (Manager) mengatur pekerjaan tim");
        }
    }
}

