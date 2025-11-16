Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Enter a username ")
        Dim UserName As String = Console.ReadLine()
        If Len(UserName) < 6 Then
            Console.WriteLine("Please enter a username thats 6 or more characters")
            UserName = Console.ReadLine()
        End If

        'Capitalize 1st and 5th characters'
        Console.WriteLine(
            UCase(UserName(0)) &          'Capitalize the left most char'
            Mid(UserName, 2, 4) &         'Write the middle unchanged chars'
            UCase(UserName(4)) &          'Capitalize the 5th char'
            Mid(UserName, 6)              'Write all remainint chars'
            )

        'Check if its a palindrome by unifying the capitalization and reversing the string'
        If UCase(StrReverse(UserName)) Like UCase(UserName) Then
            Console.WriteLine("Thats a palindrome!")

        End If

    End Sub
End Module
