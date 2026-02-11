Imports Microsoft.VisualBasic

Public Class POJO

    Public Class RootResponse
        Public Property payInstrument As PayInstrument
    End Class

    Public Class PayInstrument
        Public Property merchDetails As MerchDetails
        Public Property payDetails As PayDetails
        Public Property payModeSpecificData As PayModeSpecificData
        Public Property extras As Extras
        Public Property custDetails As CustDetails
        Public Property responseDetails As ResponseDetails
        Public Property atomTokenId As String
    End Class


    Public Class ResponseDetails
    Public Property statusCode As String
    Public Property message As String
        Public Property description As String

        Public Property txnStatusCode As String
        Public Property txnMessage As String
        Public Property txnDescription As String
    End Class


Public Class MerchDetails
    Public Property merchId As Integer
    Public Property merchTxnId As String
    Public Property merchTxnDate As String
End Class


Public Class PayDetails
    Public Property atomTxnId As Long
    Public Property amount As Decimal
    Public Property totalAmount As Decimal
    Public Property txnCurrency As String
    Public Property txnInitDate As String
    Public Property txnCompleteDate As String
End Class

Public Class PayModeSpecificData
    Public Property subChannel As List(Of String)
    Public Property bankDetails As BankDetails
End Class

Public Class BankDetails
    Public Property otsBankId As Integer
    Public Property bankTxnId As String
    Public Property otsBankName As String
End Class

Public Class Extras
    Public Property udf1 As String
    Public Property udf2 As String
    Public Property udf3 As String
    Public Property udf4 As String
    Public Property udf5 As String
End Class

Public Class CustDetails
    Public Property custFirstName As String
    Public Property custEmail As String
    Public Property custMobile As String
End Class


End Class
