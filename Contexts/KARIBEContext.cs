using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVCAtividade.Models;

namespace MVCAtividade.Contexts
{
    public class KARIBEContext : DbContext
    {
        public KARIBEContext(DbContextOptions<KARIBEContext> options) : base(options){}
            public DbSet<CardapioBombado> CardapioBombado{get; set;}
    }
}