using System;
using System.Collections.Generic;

namespace SistemKaryawan
{
    public class Perusahaan
    {
        private List<Karyawan> daftar = new List<Karyawan>();

        public void TambahKaryawan(Karyawan karyawan)
        {
            daftar.Add(karyawan);
        }

        public void DaftarKaryawan()
        {
            foreach (var k in daftar)
            {
                k.InfoKaryawan();
                k.Kerja();
                Console.WriteLine();
            }
        }
    }
}

