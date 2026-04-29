using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DaoPelis.Model;
using DaoPelis.Model.ClasesExt;

namespace DaoPelis
{
    public class DaoGeneros
    {
        Generacion39Entities db = new Generacion39Entities();
        public List<GeneroExt> Obtener()
        {
            List<ctl_genero> generos = db.ctl_genero.ToList();
            List<GeneroExt> generoExt = new List<GeneroExt>();

            generos = db.ctl_genero.ToList();

            foreach (var genero in generos)
            {
                GeneroExt generoEx = new GeneroExt
                {
                    idGenero = genero.idGenero,
                    genero = genero.genero,
                    activo = genero.activo
                };
                generoExt.Add(generoEx);
            }

            return generoExt;
        }
    }
}
