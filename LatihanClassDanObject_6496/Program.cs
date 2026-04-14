using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanClassDanObject_6496
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mahasiswa saya = new Mahasiswa();
            Mahasiswa kamu = new Mahasiswa();

            saya.Nim = "25.11.6496";
            saya.Nama = "Vilencia";
            saya.Ipk = 4.00f;

            kamu.Nim = "25.11.1234";
            kamu.Nama = "Cicillya";
            kamu.Ipk = 3.99f;

            saya.Regristrasi();
            saya.IsiKrs();

            kamu.Regristrasi();
            kamu.IsiKrs();

            Console.ReadKey();
        }
    }
}
