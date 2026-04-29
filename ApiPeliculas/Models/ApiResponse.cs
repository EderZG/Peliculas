using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DaoPelis.Model;
using DaoPelis.Model.ClasesExt;

namespace ApiPeliculas.Models
{
    public class ApiResponse
    {
        public bool Ok { get; set; }
        public string message { get; set; }
        public List<PeliculasExt> ls { get; set; }
        public PeliculasExt Peliculas { get; set; }
        public List<ctl_genero> lsGeneros { get; set; }
    }
}