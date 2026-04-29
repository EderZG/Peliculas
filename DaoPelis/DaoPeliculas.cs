using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using DaoPelis.Model;
using DaoPelis.Model.ClasesExt;

namespace DaoPelis
{
    public class DaoPeliculas
    {
        Generacion39Entities db = new Generacion39Entities();
        public List<PeliculasExt> Obtener()
        {
            List<Peliculas> peliculas = db.Peliculas.ToList();
            List<PeliculasExt> peliculasExt = new List<PeliculasExt>();

            peliculas = db.Peliculas.Include("ctl_genero").ToList();

            foreach (var pelicula in peliculas)
            {
                PeliculasExt peliculaExt = new PeliculasExt
                {
                    idPelicula = pelicula.idPelicula,
                    nombre = pelicula.nombre,
                    fechaEstreno = pelicula.fechaEstreno,
                    idGenero = pelicula.idGenero,
                    extensionImagen = pelicula.extensionImagen,
                    ctl_genero = new GeneroExt
                    {
                        idGenero = pelicula.ctl_genero.idGenero,
                        genero = pelicula.ctl_genero.genero,
                        activo = pelicula.ctl_genero.activo
                    }
                };
                peliculasExt.Add(peliculaExt);
            }

            return peliculasExt;
        }
        public List<PeliculasExt> Buscar(string valor)
        {
            List<Peliculas> peliculas = db.Peliculas.ToList();
            List<PeliculasExt> peliculasExt = new List<PeliculasExt>();

            peliculas = db.Peliculas.Include("ctl_genero").Where(x => x.nombre.Contains(valor)).ToList();

            foreach (var pelicula in peliculas)
            {
                PeliculasExt peliculaExt = new PeliculasExt
                {
                    idPelicula = pelicula.idPelicula,
                    nombre = pelicula.nombre,
                    fechaEstreno = pelicula.fechaEstreno,
                    idGenero = pelicula.idGenero,
                    extensionImagen = pelicula.extensionImagen,
                    ctl_genero = new GeneroExt
                    {
                        idGenero = pelicula.ctl_genero.idGenero,
                        genero = pelicula.ctl_genero.genero,
                        activo = pelicula.ctl_genero.activo
                    }
                };
                peliculasExt.Add(peliculaExt);
            }

            return peliculasExt;
        }
        public PeliculasExt ObtenerPorId(int id)
        {
            Peliculas pelicula = db.Peliculas.Include("ctl_genero").Where(x => x.idPelicula == id).FirstOrDefault();
            PeliculasExt peliculaExt = new PeliculasExt
            {
                idPelicula = pelicula.idPelicula,
                nombre = pelicula.nombre,
                fechaEstreno = pelicula.fechaEstreno,
                idGenero = pelicula.idGenero,
                extensionImagen = pelicula.extensionImagen,
                ctl_genero = new GeneroExt
                {
                    idGenero = pelicula.ctl_genero.idGenero,
                    genero = pelicula.ctl_genero.genero,
                    activo = pelicula.ctl_genero.activo
                }
            };
            return peliculaExt;
        }
        public void Agregar(Peliculas p)
        {
            Peliculas pe = db.Peliculas.Where(x => x.nombre == p.nombre).FirstOrDefault();
            if (pe != null)
            {
                throw new Exception("La pelicula ya existe");
            }
            else
            {
                db.Peliculas.Add(p);
                db.SaveChanges();
                db.Dispose();
            }
        }
        public void Editar(Peliculas p)
        {
            db.Peliculas.AddOrUpdate(p);
            db.SaveChanges();
            db.Dispose();
        }
        public void Borrar(int id)
        {
            Peliculas p = db.Peliculas.Find(id);
            if (p != null)
            {
                db.Peliculas.Remove(p);
                db.SaveChanges();
                db.Dispose();
            }
        }
    }
}
