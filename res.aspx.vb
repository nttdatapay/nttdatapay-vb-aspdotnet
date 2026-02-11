Imports System.Collections.Specialized
Imports System.Security.Cryptography
Imports System.Text
Imports System.Web.Script.Serialization
Imports POJO

Partial Class res
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim nvc As NameValueCollection = Request.Form

        Dim iv As Byte() = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15}
        Dim iterations As Integer = 65536
        Dim keysize As Integer = 256
        Dim encdata As String = nvc("encdata")
        Dim passphrase1 As String = "75AEF0FA1B94B3C10D4F5B268F757F11"
        Dim salt1 As String = "75AEF0FA1B94B3C10D4F5B268F757F11"

        Dim Decryptval As String = Decrypt(encdata, passphrase1, salt1, iv, iterations)
        Dim serializer As New JavaScriptSerializer()

        Dim result As RootResponse = serializer.Deserialize(Of RootResponse)(Decryptval)

        Dim statusCode As String = result.payInstrument.responseDetails.statusCode

        Dim message As String = result.payInstrument.responseDetails.message

        Dim description As String = result.payInstrument.responseDetails.description

        Response.Write("Status : " & statusCode & "<br/>")
        Response.Write("Message : " & message & "<br/>")
        Response.Write("Description : " & description)



    End Sub
    Public Function Encrypt(plainText As String,
                        passphrase As String,
                        salt As String,
                        iv As Byte(),
                        iterations As Integer) As String

        Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainText)
        Dim encryptedBytes As Byte() =
            EncryptBytes(plainBytes, GetSymmetricAlgorithm(passphrase, salt, iv, iterations))

        Return ByteArrayToHexString(encryptedBytes).ToUpper()
    End Function
    Public Function Decrypt(cipherText As String,
                            passphrase As String,
                            salt As String,
                            iv As Byte(),
                            iterations As Integer) As String

        Dim cipherBytes As Byte() = HexStringToByte(cipherText)
        Dim decryptedBytes As Byte() =
            DecryptBytes(cipherBytes, GetSymmetricAlgorithm(passphrase, salt, iv, iterations))

        Return Encoding.UTF8.GetString(decryptedBytes)
    End Function
    Public Function EncryptBytes(plainBytes As Byte(),
                             sa As SymmetricAlgorithm) As Byte()
        Return sa.CreateEncryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length)
    End Function
    Public Function DecryptBytes(cipherBytes As Byte(),
                             sa As SymmetricAlgorithm) As Byte()
        Return sa.CreateDecryptor().TransformFinalBlock(cipherBytes, 0, cipherBytes.Length)
    End Function
    Public Function GetSymmetricAlgorithm(passphrase As String,
                                     salt As String,
                                     iv As Byte(),
                                     iterations As Integer) As SymmetricAlgorithm

        Dim ivBytes(15) As Byte

        Dim rfcdb As New Rfc2898DeriveBytes(
        passphrase,
        Encoding.UTF8.GetBytes(salt),
        iterations,
        HashAlgorithmName.SHA512
    )

        Dim keyBytes As Byte() = rfcdb.GetBytes(32)

        Array.Copy(iv, ivBytes, Math.Min(ivBytes.Length, iv.Length))

        Dim rij As New RijndaelManaged()
        rij.Mode = CipherMode.CBC
        rij.Padding = PaddingMode.PKCS7
        rij.FeedbackSize = 128
        rij.KeySize = 128
        rij.BlockSize = 128
        rij.Key = keyBytes
        rij.IV = ivBytes

        Return rij
    End Function
    Protected Shared Function HexStringToByte(hexString As String) As Byte()
        Dim bytesCount As Integer = hexString.Length \ 2
        Dim bytes(bytesCount - 1) As Byte

        For i As Integer = 0 To bytesCount - 1
            bytes(i) = Convert.ToByte(hexString.Substring(i * 2, 2), 16)
        Next

        Return bytes
    End Function
    Public Shared Function ByteArrayToHexString(ba As Byte()) As String
        Dim hex As New StringBuilder(ba.Length * 2)

        For Each b As Byte In ba
            hex.AppendFormat("{0:x2}", b)
        Next

        Return hex.ToString()
    End Function





End Class

