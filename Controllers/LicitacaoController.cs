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
    public class LicitacaoController : ControllerBase
    {
        // Creates the context with the database
        private readonly BidsRegistrationAPIDbContext dbContext;
        public LicitacaoController(BidsRegistrationAPIDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // Do the general get in the table "Licitacao"
        [HttpGet]
        public async Task<IActionResult> GetAllLicitacoes()
        {
            var allLicitacao = await dbContext.Licitacoes.ToListAsync();

            return Ok(allLicitacao);
        }

        // Get information only from an specific id
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetLicitacaoById(Guid id)
        {
            var licitacao = await dbContext.Licitacoes.FindAsync(id);
            if (licitacao == null)
            {
                return NotFound();
            }

            return Ok(licitacao);
        }

        // Populates the table
        [HttpPost]
        public async Task<IActionResult> AddLicitacao(AddLicitacaoDto addLicitacaoDto)
        {
            var licitacaoEntity = new Licitacao()
            {
                Id = Guid.NewGuid(),
                DataHoraCadastro = DateTime.UtcNow,
                DataHoraAberturaProcesso = addLicitacaoDto.DataHoraAberturaProcesso,
                CodigoComprador = addLicitacaoDto.CodigoComprador,
                DataHoraInicioPropostas = addLicitacaoDto.DataHoraInicioPropostas,
                DataHoraFimPropostas = addLicitacaoDto.DataHoraFimPropostas,
                Observacoes = addLicitacaoDto.Observacoes,
                Resumo = addLicitacaoDto.Resumo,
                NumeroLicitacao = addLicitacaoDto.NumeroLicitacao
            };

            dbContext.Licitacoes.Add(licitacaoEntity);
            await dbContext.SaveChangesAsync();

            return Ok(licitacaoEntity);
        }

        // Updates specific informations from an specific Id
        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateLicitacao(Guid id, UpdateLicitacaoDto updateLicitacaoDto)
        {
            var licitacao = await dbContext.Licitacoes.FindAsync(id);

            if (licitacao == null)
            {
                return NotFound();
            }

            licitacao.CodigoComprador = updateLicitacaoDto.CodigoComprador;
            licitacao.Observacoes = updateLicitacaoDto.Observacoes;
            licitacao.Resumo = updateLicitacaoDto.Resumo;
            licitacao.NumeroLicitacao = updateLicitacaoDto.NumeroLicitacao;

            await dbContext.SaveChangesAsync();
            return Ok(licitacao);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteLicitacaoById(Guid id) {

            var licitacao = await dbContext.Licitacoes.FindAsync(id);
            if (licitacao == null) { return NotFound(); }

            dbContext.Licitacoes.Remove(licitacao);
            await dbContext.SaveChangesAsync();

            return Ok(licitacao);
        }
    }
}
