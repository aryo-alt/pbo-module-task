using System;
using System.Collections.Generic;

class Kendaraan
{
    public string nama;
    public int kecepatan;

    public virtual void Bergerak()
    {
        Console.WriteLine(nama + " sedang bergerak.");
    }

    public void InfoKendaraan()
    {
        Console.WriteLine("Nama: " + nama + ", Kecepatan: " + kecepatan);
    }
}

class Darat : Kendaraan
{
    public int jumlahRoda;

    public void HitungRoda()
    {
        Console.WriteLine("Jumlah roda: " + jumlahRoda);
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " bergerak di darat.");
    }
}

class Air : Kendaraan
{
    public string jenisAir;

    public void CekKondisiAir()
    {
        Console.WriteLine("Jenis air: " + jenisAir);
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " bergerak di air.");
    }
}

class Mobil : Darat
{
    public void Klakson()
    {
        Console.WriteLine("Mobil berbunyi: Tin Tin!");
    }
}

class Motor : Darat
{
    public void GasPol()
    {
        Console.WriteLine("Motor gas pol!");
    }
}

class Kapal : Air
{
    public void Berlayar()
    {
        Console.WriteLine("Kapal sedang berlayar.");
    }
}

class Perahu : Air
{
    public void Dayung()
    {
        Console.WriteLine("Perahu sedang didayung.");
    }
}

class Garasi
{
    private List<Kendaraan> daftar = new List<Kendaraan>();

    public void TambahKendaraan(Kendaraan kendaraan)
    {
        daftar.Add(kendaraan);
    }

    public void DaftarKendaraan()
    {
        foreach (var k in daftar)
        {
            k.InfoKendaraan();
            k.Bergerak();
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        // a. Buat objek garasi
        Garasi garasi = new Garasi();

        // b. Buat objek kendaraan
        Mobil mobil = new Mobil { nama = "Mobil Avanza", kecepatan = 120, jumlahRoda = 4 };
        Motor motor = new Motor { nama = "Motor Beat", kecepatan = 90, jumlahRoda = 2 };
        Kapal kapal = new Kapal { nama = "Kapal Ferry", kecepatan = 60, jenisAir = "Laut" };
        Perahu perahu = new Perahu { nama = "Perahu Kayu", kecepatan = 20, jenisAir = "Sungai" };

        // c. Tambahkan ke garasi
        garasi.TambahKendaraan(mobil);
        garasi.TambahKendaraan(motor);
        garasi.TambahKendaraan(kapal);
        garasi.TambahKendaraan(perahu);

        // d. Tampilkan semua data
        Console.WriteLine("=== DAFTAR KENDARAAN ===");
        garasi.DaftarKendaraan();

        // e. Polymorphism
        Console.WriteLine("=== POLYMORPHISM ===");
        Kendaraan k = new Motor();
        k.nama = "Motor Ninja";
        k.kecepatan = 150;
        k.Bergerak();

        // f. Method khusus
        Console.WriteLine("=== METHOD KHUSUS ===");
        mobil.Klakson();
        motor.GasPol();
        kapal.Berlayar();
        perahu.Dayung();
    }
}
