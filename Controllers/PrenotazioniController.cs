using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Verifica.Models;

namespace Verifica.Controllers
{
    public static class PrenotazioniController
    {
        public static IEnumerable<Prenotazione> Get(Utente utente)
        {
            string condition = utente.Admin ? string.Empty : $"WHERE U.id = @id";
            var table = SQLServer.Query(
                $"SELECT P.id, cod_utente, dataIngresso, dataUscita, postiLetto FROM Prenotazioni AS P JOIN Utenti AS U ON P.cod_utente = U.id {condition}",
                new Dictionary<string, object>()
                {
                    { "@id", utente.Id }
                }
            ).Rows;

            if (table.Count == 0)
            {
                return new List<Prenotazione>();
            }

            return (from DataRow row in table
                    select new Prenotazione()
                    {
                        Id = (int)row["id"],
                        CodUtente = (int)row["cod_utente"],
                        DataIngresso = (DateTime)row["dataIngresso"],
                        DataUscita = (DateTime)row["dataUscita"],
                        PostiLetto = (int)row["postiLetto"]
                    }).ToList();
        }

        public static string GetEmail(Prenotazione prenotazione)
        {
            return SQLServer.Scalar<string>("SELECT email from Prenotazioni AS P JOIN Utenti AS U ON P.cod_utente = U.id WHERE P.id = @id", new Dictionary<string, object>()
            {
                { "@id", prenotazione.Id  }
            });
        }

        public static bool Delete(int id)
        {
            return SQLServer.NonQuery("DELETE FROM Prenotazioni WHERE id = @id", new Dictionary<string, object>() { { "@id", id } }) == 1;
        }

        internal static bool Add(Prenotazione prenotazione)
        {
            if (SQLServer.Scalar<int>("SELECT COUNT(*) FROM Prenotazioni WHERE dataIngresso <= @dataUscita AND dataUscita >= @dataIngresso;", 
                new Dictionary<string, object>() 
                {
                    { "@dataIngresso", prenotazione.DataIngresso },
                    { "@dataUscita", prenotazione.DataUscita }
                }
            ) > 0)
            {
                return false;
            }

            return SQLServer.NonQuery("INSERT INTO Prenotazioni (cod_utente, dataIngresso, dataUscita, postiLetto) VALUES (@cod_utente, @dataIngresso, @dataUscita, @postiLetto)", 
                new Dictionary<string, object>()
                {
                    { "@cod_utente", prenotazione.CodUtente },
                    { "@dataIngresso", prenotazione.DataIngresso },
                    { "@dataUscita", prenotazione.DataUscita },
                    { "@postiLetto", prenotazione.PostiLetto }
                }
            ) == 1;
        }
    }
}