using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Verifica.Controllers;

namespace Verifica
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!(Session["user"] is null))
            {
                Response.Redirect("./Prenotazioni");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            var user = UtentiController.Login(username, password);

            if (user is null) 
            {
                lblMessage.Text = "Email o password non validi";
                lblMessage.CssClass = "text-danger";
                return;
            }

            Session["user"] = user;
            Response.Redirect("~/Prenotazioni");
        }
    }
}