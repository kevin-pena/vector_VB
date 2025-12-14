Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("=== Ejemplo de Memoria Dinámica en VB.NET ===")

        ' Solicitar tamaño del vector en tiempo de ejecución
        Console.Write("Ingrese el tamaño del vector: ")
        Dim tamaño As Integer = Integer.Parse(Console.ReadLine())

        ' Creación dinámica del vector
        Dim vector(tamaño - 1) As Integer

        ' Llenado del vector
        For i As Integer = 0 To vector.Length - 1
            Console.Write($"Ingrese el valor para la posición [{i}]: ")
            vector(i) = Integer.Parse(Console.ReadLine())
        Next

        ' Mostrar el contenido del vector
        Console.WriteLine(vbCrLf & "Contenido del vector:")
        For i As Integer = 0 To vector.Length - 1
            Console.WriteLine($"Posición [{i}] = {vector(i)}")
        Next

        Console.WriteLine(vbCrLf & "El vector fue creado dinámicamente en tiempo de ejecución.")
        Console.ReadKey()
    End Sub
End Module
