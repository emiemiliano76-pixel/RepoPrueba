Imports System.Drawing
Imports System.Drawing.Imaging
Imports QRCoder
Imports System.Runtime.InteropServices
Imports System.IO

<ComVisible(True)>
<Guid("115987A8-A07C-4067-A330-02C2312DDE88")>
<InterfaceType(ComInterfaceType.InterfaceIsDual)>
Public Interface iQr
    Function GenerarQR(
        cTexto As String,
        cPathDestino As String,
        Optional cTipoArchivo As Integer = 1,
        Optional cEscala As Integer = 4,
        Optional cNivel As Integer = 2
    ) As Boolean

    ' Función para obtener el error
    Function ObtenerError() As String

End Interface

<ComVisible(True)>
<Guid("144D6040-1F53-48C6-8FB5-A0BB15900927")>
<ClassInterface(ClassInterfaceType.None)>
Public Class Qr
    Implements iQr


    ' Variable para almacenar el código y descripción del error
    Private _codigoError As Integer
    Private _descripcionError As String

    ' Propiedad para acceder al error desde afuera de la DLL
    Public Function ObtenerError() As String Implements iQr.ObtenerError
        If _codigoError <> 0 Then
            Return "Código: " & _codigoError.ToString() & ", Descripción: " & _descripcionError
        Else
            Return "No hay errores."
        End If
    End Function

    ' Función para validar y crear la ruta si no existe
    Private Sub ValidarRuta(cPathDestino As String)
        Dim directoryPath As String = Path.GetDirectoryName(cPathDestino)
        If Not Directory.Exists(directoryPath) Then
            Directory.CreateDirectory(directoryPath)
        End If
    End Sub



    Public Function GenerarQR(
        cTexto As String,
        cPathDestino As String,
        Optional cTipoArchivo As Integer = 1,
        Optional cEscala As Integer = 4,
        Optional cNivel As Integer = 2
    ) As Boolean Implements iQr.GenerarQR
        Try
            ' Validar que la ruta de destino exista
            ValidarRuta(cPathDestino)

            ' Validación de parámetros
            If cEscala < 1 Or cEscala > 4 Then
                cEscala = 4 ' Valor por defecto
            End If

            If cNivel < 1 Or cNivel > 4 Then
                cNivel = 2 ' Valor por defecto
            End If

            ' Establecer el nivel de corrección basado en el parámetro
            Dim errorCorrectionLevel As QRCodeGenerator.ECCLevel
            Select Case cNivel
                Case 1
                    errorCorrectionLevel = QRCodeGenerator.ECCLevel.L ' 7% de corrección
                Case 2
                    errorCorrectionLevel = QRCodeGenerator.ECCLevel.M ' 15% de corrección
                Case 3
                    errorCorrectionLevel = QRCodeGenerator.ECCLevel.Q ' 25% de corrección
                Case 4
                    errorCorrectionLevel = QRCodeGenerator.ECCLevel.H ' 30% de corrección
                Case Else
                    errorCorrectionLevel = QRCodeGenerator.ECCLevel.M ' Valor por defecto
            End Select

            ' Generar QR con el texto
            Dim qrGenerator As New QRCodeGenerator()
            ' Creación del QR sin especificar tipo de dato incorrecto
            Dim qrData As QRCodeData = qrGenerator.CreateQrCode(cTexto, errorCorrectionLevel)
            Dim qrCode As New QRCode(qrData)

            ' Obtener la imagen del QR con la escala especificada
            Dim size As Integer = 10 * cEscala ' Ajustamos la escala
            Dim qrImage As Bitmap = qrCode.GetGraphic(size)

            ' Determinar el formato de imagen basado en cTipoArchivo
            Dim imageFormat As ImageFormat
            Select Case cTipoArchivo
                Case 1 ' JPEG
                    imageFormat = ImageFormat.Jpeg
                Case 2 ' BMP
                    imageFormat = ImageFormat.Bmp
                Case 3 ' GIF
                    imageFormat = ImageFormat.Gif
                Case 4 ' PNG
                    imageFormat = ImageFormat.Png
                Case Else
                    imageFormat = ImageFormat.Jpeg ' Valor por defecto
            End Select

            ' Guardar la imagen generada en el destino especificado
            qrImage.Save(cPathDestino, imageFormat)

            ' Devolver 1 si se generó correctamente
            Return True
        Catch ex As Exception
            ' Registrar el error en la variable
            _codigoError = 1 ' Código de error genérico
            _descripcionError = ex.Message
            Return False
        End Try
    End Function
End Class
