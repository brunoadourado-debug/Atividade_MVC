using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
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
            return _context.CardapioBombado.ToList();
        }

        public void adicionar(CardapioBombado cardapio)
        {
            _context.CardapioBombado.Add(cardapio);
            _context.SaveChanges();
            
            
        }

        public void deletar(int id)
        {
            var p = _context.CardapioBombado.FirstOrDefault(x => x.id == id);

            _context.CardapioBombado.Remove(p);
            _context.SaveChanges();
        }
    }
}