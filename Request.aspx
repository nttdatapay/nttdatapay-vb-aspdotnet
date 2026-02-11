<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Request.aspx.vb" Inherits="Request" %>

<!DOCTYPE html>
 <script src="https://pgtest.atomtech.in/staticdata/ots/js/atomcheckout.js" type="text/javascript"></script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        
 <script type="text/javascript">
     function openPay() {
       debugger
      // alert('openPay called');
     //    var rb = document.getElementById('token').value;
         var rb = document.getElementById('<%= token.ClientID %>').innerText;
      // alert("mesage:"+rb);
const options = {
    "atomTokenId": rb,
    "merchId": "317159",
"custEmail": "sagar.gopale@atomtech.in",
"custMobile": "8976286911",
"returnUrl": "http://localhost:57426/res.aspx"
}
let atom = new AtomPaynetz(options,'uat');
    }
</script>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <asp:Label ID="token" runat="server" Text="TokenNo"></asp:Label>
         
            <asp:Button ID="btmpay" Text="Pay" runat="server" OnClientClick="openPay(); return false;" />


        </div>
    </form>
</body>
</html>
