<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Verifica._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container d-flex justify-content-center align-items-center" style="height: 75vh; flex-direction: column;">
        
        <!-- Immagine di presentazione sopra il form -->
        <img src="Image/home.jpg" alt="Presentazione" class="img-fluid rounded shadow mb-4" style="max-width: 300px;" />

        <!-- Form di login -->
        <div class="card p-4 shadow-lg" style="width: 350px;">
            <h3 class="text-center mb-4">Login</h3>
                <div class="mb-3">
                    <label for="username" class="form-label">Nome Utente</label>
                    <asp:TextBox ID="txtUsername" CssClass="form-control" runat="server" placeholder="Inserisci nome utente" />
                </div>
                <div class="mb-3">
                    <label for="password" class="form-label">Password</label>
                    <asp:TextBox ID="txtPassword" CssClass="form-control" TextMode="Password" runat="server" placeholder="Inserisci password" />
                </div>
                <div class="d-grid gap-2">
                    <asp:Button ID="btnLogin" CssClass="btn btn-primary" runat="server" Text="Accedi" OnClick="btnLogin_Click" />
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </div>
        </div>
    </div>
</asp:Content>