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

        public CardapioBombado findObj(int id)
        {
            return _context.CardapioBombado.FirstOrDefault(x => x.id == id);
        }


        public void atualizar(CardapioBombado bombado)
        {
            var Procuraobj = _context.CardapioBombado.FirstOrDefault(x => x.id == bombado.id);

            Procuraobj.Prato = bombado.Prato;
            Procuraobj.CaloriasBombadas = bombado.CaloriasBombadas;
            Procuraobj.ComentarioGuloso = bombado.ComentarioGuloso;        
            
            _context.SaveChanges();
        }
    }
}