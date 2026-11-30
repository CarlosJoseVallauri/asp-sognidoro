using System;
using System.Web.UI;
using Verifica.Models;

namespace Verifica
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !(Session["user"] is null))
            { 
                lblUser.Text = $"{((Utente)Session["user"]).Username} - {((Utente)Session["user"]).Email}";
                btnLogin.Text = "Logout";
                btnLogin.Attributes["href"] = "Logout";
            }

            if (Session["user"] is null) 
            {
                btnLogin.Text = "Login";
                btnLogin.Attributes["href"] = "/";
            }
        }
    }
}