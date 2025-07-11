using BidsRegistrationAPI.Data;
using BidsRegistrationAPI.Models.DTOs;
using BidsRegistrationAPI.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BidsRegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemGenericoController : ControllerBase
    {
        private readonly BidsRegistrationAPIDbContext dbContext;
        public ItemGenericoController(BidsRegistrationAPIDbContext dbContext) { this.dbContext = dbContext; }

        [HttpGet]
        public async Task<IActionResult> GetAllItensGenericos()
        {
            var allItensGenericos = await dbContext.ItensGenericos.ToListAsync();

            return Ok(allItensGenericos);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetItemGenericoById(Guid id)
        {
            var itemGenerico = await dbContext.ItensGenericos.FindAsync(id);
            if (itemGenerico == null)
            {
                return NotFound();
            }
            return Ok(itemGenerico);
        }

        [HttpPost]
        public async Task<IActionResult> AddItemGenerico(AddItemGenericoDto addItemGenerico)
        {
            var itemGenericoEntity = new ItemGenerico()
            {
                Id = Guid.NewGuid(),
                Nome = addItemGenerico.Nome,
                DescricaoTecnicaDetalhada = addItemGenerico.DescricaoTecnicaDetalhada,
                UnidadeMedida = addItemGenerico.UnidadeMedida,
                PrecoReferenciaPadrao = addItemGenerico.PrecoReferenciaPadrao
            };

            dbContext.ItensGenericos.Add(itemGenericoEntity);
            await dbContext.SaveChangesAsync();

            return Ok(itemGenericoEntity);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateItemGenerico(UpdateItemGenericoDto updateItemGenericoDto, Guid id)
        {
            var itemGenerico = await dbContext.ItensGenericos.FindAsync(id);
            if (itemGenerico == null) { return NotFound(); }

            itemGenerico.Nome = updateItemGenericoDto.Nome;
            itemGenerico.DescricaoTecnicaDetalhada = updateItemGenericoDto.DescricaoTecnicaDetalhada;
            itemGenerico.UnidadeMedida = updateItemGenericoDto.UnidadeMedida;
            itemGenerico.PrecoReferenciaPadrao = updateItemGenericoDto.PrecoReferenciaPadrao;

            await dbContext.SaveChangesAsync();
            return Ok(itemGenerico);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteItemGenericoById(Guid id)
        {
            var itemGenerico = await dbContext.ItensGenericos.FindAsync(id);
            if (itemGenerico == null)
            {
                return NotFound();
            }

            dbContext.ItensGenericos.Remove(itemGenerico);
            await dbContext.SaveChangesAsync();

            return Ok(itemGenerico);
        }
    }
}
