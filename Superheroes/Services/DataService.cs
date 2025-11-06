using System.Collections.Generic;
using Superheroes.Models;

namespace Superheroes.Services
{
    public class DataService
    {
        public static List<Superheroe> GetSamples()
        {
            List<Superheroe> ejemplos = new List<Superheroe>();

            Superheroe ironman = new Superheroe("Iron Man", @"Assets\IronMan.jpg", true, false, true);
            Superheroe duende = new Superheroe("Duende Verde", @"Assets\DuendeVerde.jpg", false, false, false);
            Superheroe tormenta = new Superheroe("Tormenta", @"Assets\Tormenta.jpg", true, true, true);

            ejemplos.Add(ironman);
            ejemplos.Add(duende);
            ejemplos.Add(tormenta);

            return ejemplos;
        }
    }
}
