Imports System

Module Program
    Sub Main()
        ' Input data diri
        Console.Write("Masukkan Nama: ")
        Dim nama As String = Console.ReadLine()

        Console.Write("Masukkan Program Studi: ")
        Dim programStudi As String = Console.ReadLine()

        Console.Write("Masukkan Nama Kampus: ")
        Dim kampus As String = Console.ReadLine()

        Console.Write("Masukkan Hobi: ")
        Dim hobi As String = Console.ReadLine()

        ' Output Biodata
        Console.WriteLine()
        Console.WriteLine("=== Biodata ===")
        Console.WriteLine("Halo, nama saya adalah " & nama)
        Console.WriteLine("Saya kuliah pada jurusan " & programStudi & " di " & kampus)
        Console.WriteLine("Saya memiliki hobi " & hobi)

        ' Input bilangan
        Console.WriteLine()
        Console.WriteLine("=== Operasi Aritmatika ===")
        Console.Write("Masukkan bilangan pertama: ")
        Dim a As Double = Convert.ToDouble(Console.ReadLine())

        Console.Write("Masukkan bilangan kedua: ")
        Dim b As Double = Convert.ToDouble(Console.ReadLine())

        ' Operasi aritmatika
        Dim penjumlahan As Double = a + b
        Dim perkalian As Double = a * b
        Dim pembagian As Object
        Dim modulus As Object

        If b <> 0 Then
            pembagian = Math.Abs(a / b)
            modulus = Math.Abs(a Mod b)
        Else
            pembagian = "Tidak bisa dibagi nol"
            modulus = "Tidak bisa modulus dengan nol"
        End If

        ' Output hasil
        Console.WriteLine()
        Console.WriteLine("=== Hasil Operasi ===")
        Console.WriteLine("Penjumlahan : " & penjumlahan)
        Console.WriteLine("Perkalian   : " & perkalian)
        Console.WriteLine("Pembagian   : " & pembagian)
        Console.WriteLine("Modulus     : " & modulus)
    End Sub
End Module
