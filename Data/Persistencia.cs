using System.Collections.Generic;
using Cadeteria;

namespace Cadeteria.Data
{
    public class Persistencia
    {
        public static CadeteriaClass cadeteria = new CadeteriaClass("Cadeteria Central", "382328127");

        static Persistencia()
        {
            cadeteria.ListadoCadetes = new List<Cadete>
            {
                new Cadete(1, "Claribel", "Loteo Los Sauces", "391281281"),
                new Cadete(2, "Leila", "Las piedras", "1281029120"),
                new Cadete(3, "Nelson", "Medanito", "382381021902")
            };
        }
    }
}