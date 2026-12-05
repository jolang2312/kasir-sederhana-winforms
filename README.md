# Kasir Sederhana WinForms

Aplikasi kasir desktop sederhana berbasis C# WinForms (.NET 10 Windows) terhubung ke SQL Server untuk pencatatan transaksi penjualan.

## Fitur Utama
- **Input & Hitung Transaksi Kasir:** Pengelolaan item transaksi penjualan pada Form1.
- **Integrasi SQL Server:** Penyimpanan data transaksi melalui koneksi SqlClient.

## Tech Stack
- **Bahasa & Framework:** C#, .NET 10 Windows Forms
- **Database / Backend:** SQL Server (Microsoft.Data.SqlClient)
- **Autentikasi & Tools:** Visual Studio

## Struktur Projek
```text
kasirSederhana/
├── Form1.cs                    # Antarmuka & logika kasir
├── koneksi.cs                  # Koneksi SQL Server
├── Program.cs
└── kasirSederhana.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
