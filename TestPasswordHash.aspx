<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestPasswordHash.aspx.cs" Inherits="ComplaintManagement.TestPasswordHash" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Test Password Hash</title>
    <style>
        body { font-family: Arial; padding: 20px; }
        .result { background: #f0f0f0; padding: 10px; margin: 10px 0; border: 1px solid #ccc; }
        .success { background: #d4edda; border-color: #c3e6cb; }
        .error { background: #f8d7da; border-color: #f5c6cb; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Password Hash Test</h2>
        <div>
            <asp:Label ID="lblResults" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>

