# WinForms SQL CRUD

Aplikasi latihan operasi Create, Read, Update, dan Delete (CRUD) data perpustakaan menggunakan C# WinForms dan Microsoft.Data.SqlClient.

## Fitur Utama
- **Operasi CRUD Lengkap:** Tambah, tampil, ubah, dan hapus data langsung ke SQL Server.
- **Koneksi Terpusat:** Pengaturan SqlConnection dipisahkan dalam kelas Koneksi.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** SQL Server (Microsoft.Data.SqlClient)
- **Autentikasi & Tools:** Visual Studio, DataGridView

## Struktur Projek
```text
crud/
├── Form1.cs                    # Logika CRUD & tampilan DataGridView
├── koneksi.cs                  # Konfigurasi SqlConnection
├── Program.cs
└── crud.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
