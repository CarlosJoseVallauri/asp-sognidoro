using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Verifica.Controllers;
using Verifica.Models;

namespace Verifica
{
    public partial class VisualizzaPrenotazioni : Page
    {
        Utente utente { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            utente = (Utente)Session["user"];

            if (utente is null)
            {
                Session["username"] = null;
                Response.Redirect("/");
                return;
            }

            ReloadTable();
        }

        private void ReloadTable()
        {
            var prenotazioni = PrenotazioniController.Get(utente);

            if (prenotazioni.Count() == 0)
            {
                return;
            }

            if (utente.Admin)
            {
                prenotazioni =
                    (from prenotazione in prenotazioni
                     select new PrenotazioneWithEmail(prenotazione, PrenotazioniController.GetEmail(prenotazione)));
                gvPrenotazioni.Columns.Insert(gvPrenotazioni.Columns.Count - 1, new BoundField() { HeaderText = "Email", DataField = "email" });
            }

            gvPrenotazioni.DataSource = prenotazioni;
            gvPrenotazioni.DataBind();
        }

        class PrenotazioneWithEmail : Prenotazione
        {
            public PrenotazioneWithEmail(Prenotazione prenotazione, string email)
            {
                Id = prenotazione.Id;
                CodUtente = prenotazione.CodUtente;
                DataIngresso = prenotazione.DataIngresso;
                DataUscita = prenotazione.DataUscita;
                PostiLetto = prenotazione.PostiLetto;
                Email = email;
            }

            public string Email { get; set; }
        }

        protected void gvPrenotazioni_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "del" || ((Utente)Session["user"]).Admin)
            {
                return;
            }

            int id = int.Parse((string)e.CommandArgument);

            PrenotazioniController.Delete(id);
            ReloadTable();
        }

        protected void gvPrenotazioni_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            var row = e.Row;
            if (row.RowType != DataControlRowType.DataRow || !utente.Admin) return;

            var deleteBtn = e.Row.FindControl("lnkDelete");
            deleteBtn.Visible = false;
            gvPrenotazioni.Columns[gvPrenotazioni.Columns.Count - 1].Visible = false;
        }
    }
}