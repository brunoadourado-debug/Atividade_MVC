using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVCAtividade.Contexts;
using MVCAtividade.Models;

namespace MVCAtividade.Repositories
{
    public class CardapioBombadoRepository
    {
        private readonly KARIBEContext _context;

        public CardapioBombadoRepository(KARIBEContext context)
        {
            _context = context;
        }

        public List<CardapioBombado> ObterCardapio()
        {
            return _context.Cardapio.ToList();
        }
    }
}