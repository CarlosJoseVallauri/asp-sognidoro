using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Verifica.Models
{
    public class Prenotazione
    {
        public int Id { get; set; }
        public int CodUtente { get; set; }
        public DateTime DataIngresso { get; set; }
        public DateTime DataUscita { get; set; }
        public int PostiLetto { get; set; }
    }
}