Public Class Form1
    Dim num1 As Double
    Dim operador As String
    Dim novoNumero As Boolean = True
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click


    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If novoNumero Then
            txtDisplay.Text = "1"
            novoNumero = False
        Else
            txtDisplay.Text &= "1"

        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If novoNumero Then
            txtDisplay.Text = "8"
            novoNumero = False
        Else
            txtDisplay.Text &= "8"

        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If novoNumero Then
            txtDisplay.Text = "9"
            novoNumero = False
        Else
            txtDisplay.Text &= "9"
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If novoNumero Then
            txtDisplay.Text = "5"
            novoNumero = False
        Else
            txtDisplay.Text &= "5"

        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If novoNumero Then
            txtDisplay.Text = "6"
            novoNumero = False
        Else
            txtDisplay.Text &= "6"
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If novoNumero Then
            txtDisplay.Text = "7"
            novoNumero = False
        Else
            txtDisplay.Text &= "7"

        End If

    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If novoNumero Then
            txtDisplay.Text = "2"
            novoNumero = False
        Else
            txtDisplay.Text &= "2"

        End If
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If novoNumero Then
            txtDisplay.Text = "3"
            novoNumero = False
            txtDisplay.Text &= "3"

        End If
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        If novoNumero Then
            txtDisplay.Text = "4"
            novoNumero = False
        Else
            txtDisplay.Text &= "4"


        End If

    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If novoNumero Then
            txtDisplay.Text = "0"
            novoNumero = False
        Else
            txtDisplay.Text &= "0"


        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        num1 = CDbl(txtDisplay.Text.Replace(".", ","))
        operador = "*"
        novoNumero = True

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        num1 = CDbl(txtDisplay.Text.Replace(".", ","))
        operador = "-"
        novoNumero = True
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        num1 = CDbl(txtDisplay.Text.Replace(".", ","))
        operador = "+"
        novoNumero = True
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        num1 = CDbl(txtDisplay.Text.Replace(".", ","))
        operador = "/"
        novoNumero = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtDisplay.Text = "0"
        num1 = 0
        operador = ""
        novoNumero = True
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        If Not txtDisplay.Text.Contains(",") Then
            txtDisplay.Text &= ","



        End If

    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        Dim num2 As Double = CDbl(txtDisplay.Text.Replace(".", ","))
        Select Case operador
            Case "+"
                txtDisplay.Text = num1 + num2
            Case "-"
                txtDisplay.Text = num1 - num2
            Case "*"
                txtDisplay.Text = num1 * num2
            Case "/"
                If num2 <> 0 Then
                    txtDisplay.Text = "Erro"

                End If



        End Select


    End Sub
End Class
