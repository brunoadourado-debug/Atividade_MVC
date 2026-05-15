using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MVCAtividade.Models;
using MVCAtividade.Repositories;

namespace MVCAtividade.Controllers
{
    public class CardapioBombadoController : Controller
    {
        private readonly CardapioBombadoRepository _repository;

        public CardapioBombadoController(CardapioBombadoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            @ViewData["Title"] = "Lista";

            List<CardapioBombado> lista = _repository.ObterCardapio();

            ViewBag.TotalGulosos = lista.Count;

            return View(_repository.ObterCardapio());
        }

        [HttpGet]
        public IActionResult Cadastro()
        {

            @ViewData["Title"] = "Cadastro";
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(CardapioBombado bombado)
        {
            // string notaString = Request.Form["calorias"].ToString().Replace(".",",");
            // if(decimal.TryParse(notaString,  out var notaConvertida))
            // {
            //     bombado.ComentarioGuloso = notaConvertida.ToString();

            // }

            _repository.adicionar(bombado);
            
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Deletar(int id)
        {
            _repository.deletar(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var cardapio = _repository.findObj(id);

            return View(cardapio);
        }

        [HttpPost]
        public IActionResult Atualizar(CardapioBombado cardapio)
        {
            
            Console.WriteLine($"ID recebido: {cardapio.id}"); // se imprimir 0, o hidden não está funcionando

            _repository.atualizar(cardapio);
            
            return RedirectToAction("Index");
        }


    }
}