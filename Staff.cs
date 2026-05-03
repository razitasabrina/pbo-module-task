using System;

namespace SistemKaryawan
{
    public class Staff : Tetap
    {
        public void KerjakanTugas()
        {
            Console.WriteLine(Nama + " mengerjakan tugas");
        }

        public override void Kerja()
        {
            Console.WriteLine(Nama + " (Staff) menyelesaikan tugas");
        }
    }
}

