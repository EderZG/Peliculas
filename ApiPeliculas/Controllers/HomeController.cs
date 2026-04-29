using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Net.Http;
using System.ServiceModel;
using System.Web;
using System.Web.Mvc;
using ApiPeliculas.Models;
using DaoPelis.Model;
using DaoPelis.Model.ClasesExt;
using Newtonsoft.Json;

namespace ApiPeliculas.Controllers
{
    public class HomeController : Controller
    {
        //Clientes
        public ActionResult Index()
        {
            List<PeliculasExt> ls = new List<PeliculasExt>();
            using (HttpClient cliente = new HttpClient())
            {
                cliente.BaseAddress = new Uri("http://localhost:52585/");
                var request = cliente.GetAsync("api/Values/").Result; //Ejecutar el metodo get del servicio

                if (request.IsSuccessStatusCode)
                {
                    var json = request.Content.ReadAsStringAsync().Result; //Json que recupera el metodo agregar del servicio
                    ApiResponse jsonRespuesta = JsonConvert.DeserializeObject<ApiResponse>(json); //Convierte(deserealiza) el jason en una entidad ApiResponse

                    if (jsonRespuesta.Ok)
                    {
                        ls = jsonRespuesta.ls;
                        return View(ls);
                    }
                    TempData["error"] = jsonRespuesta.message;
                    ls = jsonRespuesta.ls;
                    return View(ls);
                }
                TempData["error"] = "Error al consumir el servicio";
                return View(ls);
            }
        }
        public ActionResult Agregar()
        {
            List<ctl_genero> ls = new List<ctl_genero>();
            using (HttpClient cliente = new HttpClient())
            {
                cliente.BaseAddress = new Uri("http://localhost:52585/");
                var request = cliente.GetAsync("api/Values/ObtenerGeneros").Result; //Ejecutar el metodo get del servicio

                if (request.IsSuccessStatusCode)
                {
                    var json = request.Content.ReadAsStringAsync().Result; //Json que recupera el metodo agregar del servicio
                    ApiResponse jsonRespuesta = JsonConvert.DeserializeObject<ApiResponse>(json); //Convierte(deserealiza) el jason en una entidad ApiResponse

                    if (jsonRespuesta.Ok)
                    {
                        ls = jsonRespuesta.lsGeneros;

                        ViewBag.IdGenero = new SelectList(ls, "idGenero", "genero");

                        return View();
                    }
                    TempData["error"] = jsonRespuesta.message;
                    ls = jsonRespuesta.lsGeneros;
                    return View();
                }
                TempData["error"] = "Error al consumir el servicio";
                return View();
            }
        }
        public ActionResult AgregarPost(Peliculas p)
        {
            try
            {
                using (HttpClient cliente = new HttpClient())
                {
                    cliente.BaseAddress = new Uri("http://localhost:52585/");
                    var request = cliente.PostAsJsonAsync("api/Values/", p).Result; //Ejecutar el metodo get del servicio
                    
                    var json = request.Content.ReadAsStringAsync().Result; //Json que recupera el metodo agregar del servicio
                    ApiResponse jsonRespuesta = JsonConvert.DeserializeObject<ApiResponse>(json); //Convierte(deserealiza) el jason en una entidad ApiResponse

                    if (jsonRespuesta.Ok)
                    {
                        TempData["mensaje"] = jsonRespuesta.message;
                        return RedirectToAction("Index");
                    }
                    throw new Exception(jsonRespuesta.message);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View("Agregar");
            }
        }
        public ActionResult Edit(int id)
        {
            PeliculasExt p = new PeliculasExt();
            List<ctl_genero> ls = new List<ctl_genero>();

            using (HttpClient cliente = new HttpClient())
            {
                cliente.BaseAddress = new Uri("http://localhost:52585/");
                var request = cliente.GetAsync("api/Values/"+id).Result; //Ejecutar el metodo get del servicio

                if (request.IsSuccessStatusCode)
                {
                    string json = request.Content.ReadAsStringAsync().Result; //json que recupera el metodo agregar del servicio
                    ApiResponse jsonRespuesta = JsonConvert.DeserializeObject<ApiResponse>(json);

                    if (jsonRespuesta.Ok)
                    {
                        p = jsonRespuesta.Peliculas;
                    }
                }

                var requestGeneros = cliente.GetAsync("api/Values/ObtenerGeneros").Result; //Ejecutar el metodo get del servicio

                if(requestGeneros.IsSuccessStatusCode)
                {
                    var jsonGen = requestGeneros.Content.ReadAsStringAsync().Result; //Json que recupera el metodo agregar del servicio
                    ApiResponse jsonRespuesta = JsonConvert.DeserializeObject<ApiResponse>(jsonGen); //Convierte(deserealiza) el jason en una entidad ApiResponse
                    if (jsonRespuesta.Ok)
                    {
                        ls = jsonRespuesta.lsGeneros;
                        ViewBag.IdGenero = new SelectList(ls, "idGenero", "genero", p.idGenero);
                        return View(p);
                    }
                    TempData["error"] = jsonRespuesta.message;
                    ls = jsonRespuesta.lsGeneros;
                    return View(p);
                }
            }
            return View(p);
        }
        public ActionResult EditPost(Peliculas p)
        {
            try
            {
                using (HttpClient cliente = new HttpClient())
                {
                    cliente.BaseAddress = new Uri("http://localhost:52585/");
                    var request = cliente.PutAsJsonAsync("api/Values/", p).Result; //Ejecutar el metodo get del servicio

                    if (request.IsSuccessStatusCode)
                    {
                        TempData["mensaje"] = "Pelicula editada correctamente";
                        return RedirectToAction("Index");
                    }
                    throw new Exception("Error de comunicacion al servicio");
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View("Edit", new {id = p.idPelicula});
            }
        }
        public ActionResult DeleteCJ(int id)
        {
            try
            {
                using (HttpClient cliente = new HttpClient()) 
                { 
                    cliente.BaseAddress = new Uri("http://localhost:52585/");
                    var request = cliente.DeleteAsync("api/Values/" + id).Result;

                    var json = request.Content.ReadAsStringAsync().Result;
                    ApiResponse jsonRespuesta = JsonConvert.DeserializeObject<ApiResponse>(json);

                    if (jsonRespuesta.Ok)
                    {
                        TempData["mensaje"] = jsonRespuesta.message;
                        return RedirectToAction("Index");
                    }
                    throw new Exception(jsonRespuesta.message);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
        public ActionResult DeleteSJ(int id)
        {
            try
            {
                using (HttpClient cliente = new HttpClient())
                {
                    cliente.BaseAddress = new Uri("http://localhost:52585/");
                    var request = cliente.DeleteAsync("api/Values/" + id).Result;

                    if (request.IsSuccessStatusCode)
                    {
                        TempData["mensaje"] = "Pelicula eliminada correctamente";
                        return RedirectToAction("Index");
                    }
                    throw new Exception("Error al eliminar la pelicula");
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
