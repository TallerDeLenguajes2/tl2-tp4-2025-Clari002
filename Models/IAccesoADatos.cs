using System.Collections.Generic;

namespace Cadeteria
{
    public interface IAccesoADatos
    {
        CadeteriaClass LeerCadeteria(string archivo);
        List<Cadete> LeerCadetes(string archivo);
        void GuardarCadeteria(CadeteriaClass cadeteria, string archivo);
        void GuardarCadetes(List<Cadete> cadetes, string archivo);
    }
}