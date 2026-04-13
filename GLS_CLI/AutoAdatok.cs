using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GLS_CLI
{
    public class AutoAdatok
    {

        public DateTime Datum { get; private set; }
        public string SoforTeljesNeve { get; private set; }
        public int NapiKilometer { get; private set; }
        public int KezbesitettCsomagokSzama { get; private set; }
        public int NapiFogyasztas { get; private set; }

        public AutoAdatok(DateTime datum, string soforTeljesNeve, int napiKilometer, int kezbesitettCsomagokSzama, int napiFogyasztas)
        {
            Datum = datum;
            SoforTeljesNeve = soforTeljesNeve;
            NapiKilometer = napiKilometer;
            KezbesitettCsomagokSzama = kezbesitettCsomagokSzama;
            NapiFogyasztas = napiFogyasztas;
        }

        public AutoAdatok(string adatok)
        {

            string[] sor = adatok.Split(';');

            Datum = DateTime.Parse(sor[0]);
            SoforTeljesNeve = sor[1];
            NapiKilometer = int.Parse(sor[2]);
            KezbesitettCsomagokSzama = int.Parse(sor[3]);
            NapiFogyasztas = int.Parse(sor[4]);

        }
    }
}
