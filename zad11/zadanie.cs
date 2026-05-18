using System;

namespace WpfApp1
{
    public class Zadanie
    {
        public string Opis { get; set; }
        public int Priorytet { get; set; }
        public DateTime Termin { get; set; }
        public string Status { get; set; }

        public Zadanie(string opis, int priorytet, DateTime termin, string status)
        {
            Opis = opis;
            Priorytet = priorytet;
            Termin = termin;
            Status = status;
        }

        public override string ToString()
        {
            return $"[{Priorytet}★] {Opis} – {Status} ({Termin:dd.MM})";
        }
    }
}