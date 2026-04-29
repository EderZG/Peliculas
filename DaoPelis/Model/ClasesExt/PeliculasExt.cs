using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaoPelis.Model.ClasesExt
{
    public class PeliculasExt
    {
        public int idPelicula { get; set; }
        public string nombre { get; set; }
        public Nullable<System.DateTime> fechaEstreno { get; set; }
        public Nullable<int> idGenero { get; set; }
        public string extensionImagen { get; set; }

        public GeneroExt ctl_genero { get; set; }
    }
}
