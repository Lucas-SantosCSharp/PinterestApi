using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiPinterest.Context;
using ApiPinterest.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiPinterest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagensControllers : ControllerBase
    {
        private readonly AgendaContext _context;

        public ImagensControllers(AgendaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult PostImagem(Imagens imagem)
        {
            _context.Imagens.Add(imagem);
            _context.SaveChanges();
            return Ok(imagem);
        }
        
        [HttpGet]
public IActionResult ObterTodas()
{
    var imagens = _context.Imagens.ToList();
    return Ok(imagens);
}


        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var imagem = _context.Imagens.Find(id);
            if (imagem == null)
            {
                return NotFound();
            }
            return Ok(imagem);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarImagem(int id, Imagens imagemAtualizada)
        {
            var imagem = _context.Imagens.Find(id);
            if (imagem == null)
            {
                return NotFound();
            }

            imagem.Nome = imagemAtualizada.Nome;
            imagem.NomeImagem = imagemAtualizada.NomeImagem;
            imagem.UrlImagem = imagemAtualizada.UrlImagem;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeletarImagem(int id)
        {
            var imagem = _context.Imagens.Find(id);
            if (imagem == null)
            {
                return NotFound("Imagem não encontrada");
            }

            _context.Imagens.Remove(imagem);
            _context.SaveChanges();

            return NoContent();
        }
    }
}