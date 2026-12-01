Public Class FrmVectoresYFor

    Dim V(10) As Integer
    Dim Contador As Integer = -1

    Private Sub FrmVectoresYFor_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim Z As Integer = 0
        Dim FinFor As Integer = 10

        Dim Contador As Integer = 0

        For Z = 1 To FinFor

            'El código dentro se va a repetir 
            Contador = Contador + 1
            'Z = Z + 1
            MsgBox(Z)

        Next


        'Acordate que los BUCLES que haga un FOR se llama ITERACION

        'Prueba de escritorio
        'Para Z = 0
        'Para Z = 1
        'Para Z = 2
        'Para Z = 3
        'Para Z = 4
        'Para Z = 5
        'Para Z = 6
        'Para Z = 7
        'Para Z = 8
        'Para Z = 9
        'Para Z = 10

    End Sub

    Private Sub BtnVector_Click(sender As Object, e As EventArgs) Handles BtnVector.Click

        'Variable de tipo entera, que en este caso es un vector, por que es un vector? porque tiene índice
        Dim Proteina(5) As Integer

        Proteina(0) = 20
        Proteina(1) = 9
        Proteina(2) = 18
        Proteina(3) = 46
        Proteina(4) = 78



        Dim K As Integer

        For K = 0 To 4

            MsgBox("El valor del vector PROTEÍNA en la posición " & K & " es " & Proteina(K))

        Next
        LstVector.Items.Add(K)

        'MsgBox("El valor del vector PROTEÍNA en la posición 0 es " & Proteina(0))
        'MsgBox("El valor del vector PROTEÍNA en la posición 1 es " & Proteina(1))
        'MsgBox("El valor del vector PROTEÍNA en la posición 2 es " & Proteina(2))
        'MsgBox("El valor del vector PROTEÍNA en la posición 3 es " & Proteina(3))
        'MsgBox("El valor del vector PROTEÍNA en la posición 4 es " & Proteina(4))



    End Sub

    Private Sub BtnCargarVector_Click(sender As Object, e As EventArgs) Handles BtnCargarVector.Click
        Dim Valor As Integer

        Contador = Contador + 1

        'Aca valido que si el usuario no ingresa nada, al menos le pongo un CERO (0)
        If Trim(TxtNro.Text) = "" Then
            TxtNro.Text = 0
        End If

        'Aca estoy validando que no se ingresen mas posiciones de las declaradas en el V(10)
        If Contador > 10 Then
            MsgBox("No se puede seguir cargando el vector porque se encuentra lleno")
            Exit Sub
        End If

        Valor = CInt(TxtNro.Text)

        V(Contador) = Valor

        CargarLstVector()

        'Cualquiera de los dos esta bien
        TxtNro.Clear()
        TxtNro.Text = ""

        TxtNro.Focus() 'La propiedad focus le pasa el foco al objeto

    End Sub


    Private Sub CargarLstVector()

        LstVector.Items.Clear()

        Dim i As Integer

        For i = 0 To 10
            On Error Resume Next
            If V(i) <> 0 Then

                LstVector.Items.Add(V(i))

            End If

        Next

    End Sub

    Private CargarLstVectorTodo

    Private Sub BtnModificarValor_Click(sender As Object, e As EventArgs) Handles BtnModificarValor.Click

        Dim Indice As Integer

        Dim NuevoValor As Integer

        Indice = Val(InputBox("Indique valor del índice", "DEL CERO AL NUEVE", 0))

        NuevoValor = Val(InputBox("Ingrese un valor entero", "Cualquiera", 0))
        '

        'Validar que sea índice válido
        'Validar que el numero ingresado sea entero
        'Validar que sea un número

        V(Indice) = NuevoValor

        Call CargarLstVector()

    End Sub

    Private Sub LstVector_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LstVector.SelectedIndexChanged

    End Sub
End Class