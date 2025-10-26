<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Welcome.aspx.vb" Inherits="LanazaSystem.Welcome" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Welcome Page</title>
    <style>
        body {
            margin: 0;
            height: 100vh;
            background: linear-gradient(135deg, #d6b8ff, #b48ef7);
            display: flex;
            justify-content: center;
            align-items: center;
            font-family: 'Poppins', sans-serif;
        }

        .welcome-container {
            background: rgba(255, 255, 255, 0.25);
            backdrop-filter: blur(12px);
            padding: 40px 50px;
            border-radius: 25px;
            text-align: center;
            box-shadow: 0 8px 25px rgba(155, 89, 182, 0.3);
            animation: fadeIn 0.8s ease;
        }

        @keyframes fadeIn {
            from {opacity: 0; transform: translateY(-20px);}
            to {opacity: 1; transform: translateY(0);}
        }

        h1 {
            color: #6a0dad;
            font-size: 2.5rem;
            margin-bottom: 10px;
        }

        p {
            color: #333;
            font-size: 1.2rem;
            margin-bottom: 20px;
        }

        .btn {
            background-color: #a678f4;
            color: white;
            padding: 12px 30px;
            border: none;
            border-radius: 25px;
            font-size: 16px;
            cursor: pointer;
            transition: all 0.3s ease;
        }

        .btn:hover {
            background-color: #8d5de2;
            transform: scale(1.05);
        }

        .icon {
            font-size: 50px;
            margin-bottom: 10px;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="welcome-container">
            <div class="icon">💜</div>
            <h1>Welcome!</h1>
            <p>You have successfully logged in ✨</p>
            <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn" OnClick="btnLogout_Click" />
        </div>
    </form>
</body>
</html>
