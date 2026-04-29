using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;
using DaoPelis;
using DaoPelis.Model;
using DaoPelis.Model.ClasesExt;

namespace ApiPeliculas.Controllers
{
    public class ValuesController : ApiController //Servicio Rest
    {
        private DaoPeliculas dao = new DaoPeliculas();
        // GET api/values
        public IHttpActionResult Get()
        {
            try
            {
                return Ok(new
                {
                    ok = true,
                    message = "Listado de Peliculas",
                    ls = dao.Obtener()
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    ok = false,
                    message = ex.Message,
                    ls = new List<PeliculasExt>()
                });
            }
        }
        public List<PeliculasExt> Get(string valor)
        {
            return dao.Buscar(valor);
        }

        // GET api/values/5
        [HttpGet]
        [Route("api/Values/ObtenerGeneros")]
        public IHttpActionResult ObtenerGeneros()
        {
            try
            {
                return Ok(new
                {
                    ok = true,
                    message = "Listado de Generos",
                    lsGeneros = new DaoGeneros().Obtener()
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    ok = false,
                    message = ex.Message,
                    ls = new List<ctl_genero>()
                });
            }
        }

        // POST api/values
        public IHttpActionResult Post(Peliculas p)
        {
            try
            {
                dao.Agregar(p);
                return Ok(new
                { 
                    ok = true,
                    message = "Se agrego correctamente"
                });
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, new
                {
                    ok = false,
                    message = ex.Message
                });
            }
        }

        // PUT api/values/5
        public void Put(Peliculas p)
        {
            dao.Editar(p);
        }

        // DELETE api/values/5
        public IHttpActionResult Delete(int id)
        {
            try
            {
                dao.Borrar(id);
                return Ok(new
                {
                    ok = true,
                    message = "Película eliminada correctamente"
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    ok = false,
                    message = ex.Message
                });
            }
        }
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            try
            {
                dao.ObtenerPorId(id);
                return Ok(new
                {
                    ok = true,
                    message = "Película obtenida correctamente",
                    Peliculas = dao.ObtenerPorId(id)
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    ok = false,
                    message = ex.Message,
                    Peliculas = (Peliculas)null
                });
            }
        }
    }
}
