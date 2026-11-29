using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Verifica.Models;

namespace Verifica.Controllers
{
    public static class UtentiController
    {
        public static Utente Login(string username, string password) 
        {
            var users = SQLServer.Query("SELECT id, email, username, admin FROM Utenti WHERE username = @username AND password = @password", new Dictionary<string, object>
            {
                { "@username", username },
                { "@password", password }
            }).Rows;

            if (users.Count != 1) 
            {
                return null;
            }

            return users[0].ToUser();
        }

        private static Utente ToUser(this DataRow row)
        {
            return new Utente()
            {
                Id = (int)row["id"],
                Email = (string)row["email"],
                Username = (string)row["username"],
                Admin = (bool)row["admin"]
            };
        }
    }
}