using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Verifica.Controllers;
using Verifica.Models;

namespace Verifica
{
    public partial class Prenota : Page
    {
        Utente utente { get; set; } 
        protected void Page_Load(object sender, EventArgs e)
        {
            utente = (Utente)Session["user"];
            if (utente is null)
            {
                Response.Redirect("~/");
                return;
            }
            if (utente.Admin)
            {
                Response.Redirect("~/Prenotazioni");
                return;
            }
        }
        protected void btn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            if (!PrenotazioniController.Add(new Prenotazione()
            {
                CodUtente = utente.Id,
                DataIngresso = ToDate(txtIngresso.Text),
                DataUscita = ToDate(txtUscita.Text),
                PostiLetto = int.Parse(txtPosti.Text)
            }))
            {
                return;
            }

            Response.Redirect("~/Prenotazioni");
        }

        protected void dateNow_Validate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = ToDate(args.Value) > DateTime.Today;
        }

        protected DateTime ToDate(string date)
        {
            return DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None);
        }
    }
}