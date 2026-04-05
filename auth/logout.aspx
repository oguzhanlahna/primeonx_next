<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="logout.aspx.cs" Inherits="primeonx_next.logout" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Çıkış Yapılıyor | primeonX</title>
    <link href="<%= ResolveUrl("~/assets/css/pages/logout.css") %>" rel="stylesheet" type="text/css" />
</head>
<body class="logout-page">
    <form id="form1" runat="server">
        <div class="logout-shell">
            <div class="logout-card">
                <div class="logout-spinner"></div>
                <h1>Çıkış yapılıyor</h1>
                <p>Oturumunuz güvenli şekilde sonlandırılıyor...</p>
            </div>
        </div>
    </form>
</body>
</html>
