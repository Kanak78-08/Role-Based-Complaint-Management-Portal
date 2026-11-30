<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ComplaintManagement.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Complaint Management System - TCIL</title>
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="header-container">
            <div class="header-content">
                <img src="Images/tcil.png" alt="TCIL Logo" class="logo" />
                <div class="company-info">
                    <h1>Telecommunications Consultants India Limited</h1>
                    <p class="subtitle">(A Government of India Enterprise)</p>
                </div>
            </div>
        </div>
        
        <div class="main-container">
            <div class="welcome-section">
                <h2>Welcome to Complaint Management System</h2>
                <div class="login-buttons">
                    <asp:Button ID="btnUserLogin" runat="server" Text="User" CssClass="btn btn-primary" OnClick="btnUserLogin_Click" />
                    <asp:Button ID="btnAdminLogin" runat="server" Text="Admin" CssClass="btn btn-primary" OnClick="btnAdminLogin_Click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>

