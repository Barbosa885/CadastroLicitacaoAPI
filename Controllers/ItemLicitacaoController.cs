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
    public class ItemLicitacaoController : ControllerBase
    {
        private readonly BidsRegistrationAPIDbContext dbContext;
        public ItemLicitacaoController(BidsRegistrationAPIDbContext dbContext) { this.dbContext = dbContext; }

        [HttpGet]
        public async Task<IActionResult> GetAllItensLicitacao()
        {
            var allItensLicitacao = await dbContext.ItensLicitacoes
                                       .Include(il => il.Licitacao)
                                       .Include(il => il.ItemGenerico)
                                       .ToListAsync();
            return Ok(allItensLicitacao);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetItemLicitacaoById(Guid id)
        {
            var itemLicitacao = await dbContext.ItensLicitacoes
                               .Include(il => il.Licitacao)
                               .Include(il => il.ItemGenerico) // <--- Garante que ItemGenerico seja carregado
                               .FirstOrDefaultAsync(il => il.Id == id); // <--- FirstOrDefaultAsync e await
            return Ok(itemLicitacao);
        }

        [HttpPost]
        public async Task<IActionResult> AddItemGenerico(AddItemLicitacaoDto addItemLicitacao)
        {
            var itemLicitacaoEntity = new ItemLicitacao()
            {
                Id = Guid.NewGuid(),
                LicitacaoId = addItemLicitacao.LicitacaoId,
                ItemGenericoRefId = addItemLicitacao.ItemGenericoRefId,
                Quantidade = addItemLicitacao.Quantidade,
                PrecoUnitarioEstimado = addItemLicitacao.PrecoUnitarioEstimado,
                DescricaoComplementar = addItemLicitacao.DescricaoComplementar
            };

            dbContext.ItensLicitacoes.Add(itemLicitacaoEntity);
            await dbContext.SaveChangesAsync();

            return Ok(itemLicitacaoEntity);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateItemLicitacaoById(UpdateItemLicitacaoDto updateItemLicitacaoDto, Guid id)
        {
            var itemLicitacao = await dbContext.ItensLicitacoes.FindAsync(id);                        
            if (itemLicitacao == null)
            {
                return NotFound();
            }
            itemLicitacao.Quantidade = updateItemLicitacaoDto.Quantidade;
            itemLicitacao.DescricaoComplementar = updateItemLicitacaoDto.DescricaoComplementar;
            itemLicitacao.PrecoUnitarioEstimado = updateItemLicitacaoDto.PrecoUnitarioEstimado;

            await dbContext.SaveChangesAsync();
            return Ok(itemLicitacao);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> RemoveItemLicitacaoById(Guid id)
        {
            var itemLicitacao = await dbContext.ItensLicitacoes.FindAsync(id);
            if (itemLicitacao == null)
            {
                return NotFound();
            }

            dbContext.ItensLicitacoes.Remove(itemLicitacao);
            await dbContext.SaveChangesAsync();
            return Ok(itemLicitacao);
        }
    }
}
