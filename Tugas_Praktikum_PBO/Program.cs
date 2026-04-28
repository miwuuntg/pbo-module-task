
using System.Reflection.PortableExecutable;
using TugasPraktikum;

namespace TugasPraktikum
{
    class Kendaraan
    {
        public string nama { get; set; }
        public int kecepatan { get; set; }

        public Kendaraan(string nama, int kecepatan)
        {
            this.nama = nama;
            this.kecepatan = kecepatan;
        }

        public virtual void Bergerak()
        {
            Console.WriteLine($"Kendaraan {nama} telah bergerak dengan kecepatan {kecepatan} km/jam");
        }

        public void InfoKendaraan()
        {
            Console.WriteLine($"Nama kendaraan : {nama}");
            Console.WriteLine($"Kecepatan : {kecepatan}");
        }
    }

    class Darat : Kendaraan
    {
        public int jumlahRoda { get; set; }

        public Darat(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan)
        {
            this.jumlahRoda = jumlahRoda;
        }

        public void HitungRoda()
        {
            Console.WriteLine($"{nama} memiliki jumlah roda sebanyak {jumlahRoda}.");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"{nama} dengan jumlah roda {jumlahRoda} telah bergerak di darat dengan kecepatan {kecepatan} km/jam");
        }
    }

    class Air : Kendaraan
    {
        public string jenisAir { get; set; }

        public Air(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan)
        {
            this.jenisAir = jenisAir;
        }

        public void CekKondisiAir()
        {
            Console.WriteLine($"{nama} dijalankan di {jenisAir}");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"{nama} telah bergerak di Air {jenisAir} dengan kecepatan {kecepatan} km/jam");
        }
    }

    class Mobil : Darat
    {
        public Mobil(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan, jumlahRoda)
        { }

        public void Klakson()
        {
            Console.WriteLine($"Mobil {nama} membunyikan klakson");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Mobil {nama} telah bergerak dengan kecepatan {kecepatan} km/jam");
        }
    }

    class Motor : Darat
    {
        public Motor(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan, jumlahRoda)
        { }

        public void GasPol()
        {
            Console.WriteLine($"Motor {nama} telah di gas pol sampai kecepatan {kecepatan} km/jam");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Motor {nama} telah bergerak dengan kecepatan {kecepatan} km/jam");
        }
    }

    class Kapal : Air
    {
        public Kapal(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan, jenisAir)
        { }

        public void Berlayar()
        {
            Console.WriteLine($"Kapal {nama} telah berlayar");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Kapal {nama} telah bergerak dengan kecepatan {kecepatan} km/jam di air {jenisAir}");
        }
    }

    class Perahu : Air
    {
        public Perahu(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan, jenisAir)
        { }

        public void Dayung()
        {
            Console.WriteLine($"Perahu {nama} sedang didayung");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Perahu {nama} telah bergerak dengan kecepatan {kecepatan} km/jam di air {jenisAir}");
        }
    }

    class Garasi
    {
        public string nama { get; set; }
        public List<Kendaraan> daftarKendaraan { get; set; }


        public Garasi(string nama, List<Kendaraan> daftarKendaraan)
        {
            this.nama = nama;
            this.daftarKendaraan = daftarKendaraan;
        }

        public void TambahKendaraan(Kendaraan kendaraan)
        {
            daftarKendaraan.Add(kendaraan);
            Console.WriteLine($"{kendaraan.nama} telah ditambahkan");
        }

        public void DaftarKendaraan()
        {
            Console.WriteLine("Daftar Kendaraan");
            foreach (var kendaraan in daftarKendaraan)
            {
                if (kendaraan is Mobil mobil)
                {
                    Console.WriteLine($"Nama : {mobil.nama}, Kecepatan : {mobil.kecepatan}, Jumlah roda : {mobil.jumlahRoda}");
                }

                else if (kendaraan is Motor motor)
                {
                    Console.WriteLine($"Nama : {motor.nama}, Kecepatan : {motor.kecepatan}, Jumlah roda : {motor.jumlahRoda}");
                }

                else if (kendaraan is Darat darat)
                {
                    Console.WriteLine($"Nama : {darat.nama}, Kecepatan : {darat.kecepatan}, Jumlah roda : {darat.jumlahRoda}");
                }

                else if (kendaraan is Kapal kapal)
                {
                    Console.WriteLine($"Nama : {kapal.nama}, Kecepatan : {kapal.kecepatan}, Jenis air : {kapal.jenisAir}");
                }

                else if (kendaraan is Perahu perahu)
                {
                    Console.WriteLine($"Nama : {perahu.nama}, Kecepatan : {perahu.kecepatan}, Jenis air : {perahu.jenisAir}");
                }

                else if (kendaraan is Air air)
                {
                    Console.WriteLine($"Nama : {air.nama}, Kecepatan : {air.kecepatan}, Jenis air : {air.jenisAir}");
                }
            }
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            List<Kendaraan> DaftarKendaraan = new List<Kendaraan>();
            Garasi garasi = new Garasi("Daftar Garasi", DaftarKendaraan);

            Darat darat = new Darat("Bus", 50, 8);
            Air air = new Air("Kapal titanic", 30, "laut");
            Mobil mobil = new Mobil("Honda Civic", 100, 4);
            Motor motor = new Motor("Ducati Panigale", 60, 2);
            Kapal kapal = new Kapal("Britannic", 50, "laut");
            Perahu perahu = new Perahu("Boston Whaler", 70, "laut");

            garasi.TambahKendaraan(darat);
            garasi.TambahKendaraan(air);
            garasi.TambahKendaraan(mobil);
            garasi.TambahKendaraan(motor);
            garasi.TambahKendaraan(kapal);
            garasi.TambahKendaraan(perahu);
            Console.WriteLine("");

            garasi.DaftarKendaraan();
            Console.WriteLine("");

            Console.WriteLine("Polymorfism :");
            foreach (var kendaraan in garasi.daftarKendaraan)
            {
                kendaraan.Bergerak();
            }
            Console.WriteLine("");

            Console.WriteLine("Method Khusus : ");
            darat.HitungRoda();
            air.CekKondisiAir();
            mobil.Klakson();
            motor.GasPol();
            kapal.Berlayar();
            perahu.Dayung();

            mobil.Bergerak();
            kapal.Bergerak();

            Console.WriteLine($"Nama: {mobil.nama}");
            Console.WriteLine($"Kecepatan: {mobil.kecepatan}");
            Console.WriteLine($"Jumlah roda: {mobil.jumlahRoda}");

            Kendaraan kendaraan1 = new Motor("Supra", 60, 2);
            kendaraan1.Bergerak();
        }
    }
}
