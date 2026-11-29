using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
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
            }
        }
    }
}