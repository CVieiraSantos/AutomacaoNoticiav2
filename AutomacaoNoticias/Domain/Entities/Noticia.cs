using AutomacaoNoticias.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomacaoNoticias.Domain.Entities
{
    public class Noticia : Base
    {
        public string TituloNoticia { get; set; } = null!;
        public int SubNoticiaId { get; set; }
        public SubNoticia SubNoticia { get; set; } = null!;

        public override string ToString()
        {
            var titulo = (TituloNoticia ?? string.Empty).Trim();
            var subtitulo = (SubNoticia?.TituloSubnoticia ?? string.Empty).Trim();
            return string.Concat(titulo, Environment.NewLine, subtitulo);
        }
    }
}