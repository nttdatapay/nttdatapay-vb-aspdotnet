Imports System
Imports System.Collections.Generic
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.Script.Serialization
Imports System.Net
Imports System.Text
Imports System.IO
Imports System.Security.Cryptography
Imports POJO


Partial Class Request
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            Dim passphrase As String = "A4476C2062FFA58980DC8F79EB6A799E"
            Dim salt As String = "A4476C2062FFA58980DC8F79EB6A799E"
            Dim passphrase1 As String = "75AEF0FA1B94B3C10D4F5B268F757F11"
            Dim salt1 = "75AEF0FA1B94B3C10D4F5B268F757F11"
            Dim iv As Byte() = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15}
            Dim iterations As Integer = 65536
            Dim Mid = "317159"
            Dim uId = ""
            Dim pwd = "Test@123"
            Dim mtxnid = "test000123"
            Dim mtxndate = "2022-03-07 20:46:00"
            Dim amt = "100"
            Dim prd = "NSE"
            Dim txncur = "INR"
            Dim cacc = "213232323"
            Dim cmail = "test@nttdata.com"
            Dim cmob = "9404336081"
            Dim u1 = ""
            Dim u2 = ""
            Dim u3 = ""
            Dim u4 = ""
            Dim u5 = ""

            Dim json As String = "{" & """payInstrument"":{" & """headDetails"":{" & """version"":""OTSv1.1""," & """api"":""AUTH""," & """platform"":""FLASH""" & "}," & """merchDetails"":{" & """merchId"":""" & Mid & """," & """userId"":""" & uId & """," & """password"":""" & pwd & """," & """merchTxnId"":""" & mtxnid & """," & """merchTxnDate"":""" & mtxndate & """" & "}," & """payDetails"":{" & """amount"":""" & amt & """," & """product"":""" & prd & """," & """txnCurrency"":""" & txncur & """," & """custAccNo"":""" & cacc & """" & "}," & """custDetails"":{" & """custEmail"":""" & cmail & """," & """custMobile"":""" & cmob & """" & "}," & """extras"":{" & """udf1"":""" & u1 & """," & """udf2"":""" & u2 & """," & """udf3"":""" & u3 & """," & """udf4"":""" & u4 & """," & """udf5"":""" & u5 & """" & "}" & "}" & "}"

            Dim Encryptval = Encrypt(json, passphrase, salt, iv, iterations)

            Dim testurleq = "https://caller.atomtech.in/ots/aipay/auth?merchId=317159&encData=" + Encryptval
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            Dim Request As HttpWebRequest = HttpWebRequest.Create(testurleq)
            Request.Proxy.Credentials = CredentialCache.DefaultCredentials
            Dim Encoding As New UTF8Encoding()
            Dim Data As Byte() = Encoding.GetBytes(json)
            Request.ProtocolVersion = HttpVersion.Version11
            Request.Method = "POST"
            Request.ContentType = "application/json"
            Request.ContentLength = Data.Length
            Request.Timeout = 600000
            Dim stream As Stream = Request.GetRequestStream()
            stream.Write(Data, 0, Data.Length)
            stream.Close()
            Dim Response As HttpWebResponse = CType(Request.GetResponse(), HttpWebResponse)
            Dim jsonresponse = Response.ToString()
            Dim responseText As String
            Using reader1 As New StreamReader(Response.GetResponseStream())
                responseText = reader1.ReadToEnd()
            End Using
            Dim Uri = New Uri("http://atom.in?" + responseText)
            Dim Query = HttpUtility.ParseQueryString(Uri.Query)
            Dim encData = Query.Get("encData")

            Dim Decryptval = Decrypt(encData, passphrase1, salt1, iv, iterations)
            Dim tokenResponse As PayInstrument = Nothing
            Dim serializer As New JavaScriptSerializer()
            tokenResponse = serializer.Deserialize(Of PayInstrument)(Decryptval)
            Dim atomTokenId As String = tokenResponse.atomTokenId

            token.Text = atomTokenId


        Catch ex As Exception
            ' Handle exception
        End Try
    End Sub

    Public Shared Function byteToHexString(ByVal byData As Byte()) As String
        Dim sb As New StringBuilder(byData.Length * 2)
        For i As Integer = 0 To byData.Length - 1
            Dim v As Integer = (byData(i) And 255)
            If v < 16 Then
                sb.Append("0")
            End If
            sb.Append(v.ToString("X"))
        Next
        Return sb.ToString()
    End Function

    Public Function Encrypt(ByVal plainText As String, ByVal passphrase As String, ByVal salt As String, ByVal iv As Byte(), ByVal iterations As Integer) As String
        Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainText)
        Dim data As String = ByteArrayToHexString(Encrypt(plainBytes, GetSymmetricAlgorithm(passphrase, salt, iv, iterations))).ToUpper()
        Return data
    End Function

    Public Function Decrypt(plainText As String, passphrase As String, salt As String, iv As Byte(), iterations As Integer) As String
        Dim str As Byte() = HexStringToByte(plainText)

        Dim data1 As String = Encoding.UTF8.GetString(Decrypt(str, GetSymmetricAlgorithm(passphrase, salt, iv, iterations)))
        Return data1
    End Function

    Public Function Encrypt(plainBytes As Byte(), sa As SymmetricAlgorithm) As Byte()
        Return sa.CreateEncryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length)
    End Function

    Public Function Decrypt(plainBytes As Byte(), sa As SymmetricAlgorithm) As Byte()
        Return sa.CreateDecryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length)
    End Function

    Public Function GetSymmetricAlgorithm(passphrase As String, salt As String, iv As Byte(), iterations As Integer) As SymmetricAlgorithm
        Dim saltBytes(15) As Byte
        Dim ivBytes(15) As Byte

        Dim rfcdb As New Rfc2898DeriveBytes(passphrase, Encoding.UTF8.GetBytes(salt), iterations, HashAlgorithmName.SHA512)
        saltBytes = rfcdb.GetBytes(32)

        Dim tempBytes As Byte() = iv
        Array.Copy(tempBytes, ivBytes, Math.Min(ivBytes.Length, tempBytes.Length))

        Dim rij As New RijndaelManaged()
        rij.Mode = CipherMode.CBC
        rij.Padding = PaddingMode.PKCS7
        rij.FeedbackSize = 128
        rij.KeySize = 128
        rij.BlockSize = 128
        rij.Key = saltBytes
        rij.IV = ivBytes

        Return rij
    End Function

    Protected Shared Function HexStringToByte(hexString As String) As Byte()
        Try
            Dim bytesCount As Integer = hexString.Length \ 2
            Dim bytes(bytesCount - 1) As Byte
            For x As Integer = 0 To bytesCount - 1
                bytes(x) = Convert.ToByte(hexString.Substring(x * 2, 2), 16)
            Next
            Return bytes
        Catch
            Throw
        End Try
    End Function

    Public Shared Function ByteArrayToHexString(ba As Byte()) As String
        Dim hex As New StringBuilder(ba.Length * 2)
        For Each b As Byte In ba
            hex.AppendFormat("{0:x2}", b)
        Next
        Return hex.ToString()
    End Function



End Class
