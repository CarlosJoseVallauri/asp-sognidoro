using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Verifica.Models
{
    public class Utente
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public bool Admin { get; set; }
    }
}