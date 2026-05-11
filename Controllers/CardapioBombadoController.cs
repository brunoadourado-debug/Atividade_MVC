using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MVCAtividade.Repositories;

namespace MVCAtividade.Controllers
{
    [Route("[controller]")]
    public class CardapioBombadoController : Controller
    {
        private readonly CardapioBombadoRepository _repository;

        public CardapioBombadoController(CardapioBombadoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View();
        }

        
    }
}