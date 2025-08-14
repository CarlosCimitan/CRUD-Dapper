using CRUDDapper.DTOs;
using CRUDDapper.Model;
using CRUDDapper.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUDDapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var usuario = await _usuarioService.ObterTodos();
            return Ok(usuario);
        }

        [HttpGet("GetById")]
        public async Task<ActionResult> GetById(int id)
        {
            var usuario = await _usuarioService.ObterPorId(id);
            return Ok(usuario);
        }

        [HttpPost("PostUser")]
        public async Task<ActionResult> PostUser(CriarUsuarioDto dto)
        {
            var usuario = await _usuarioService.CriarUsuario(dto);
            return Ok(usuario);
        }

        [HttpPut("PutUser")]
        public async Task<ActionResult> PutUser(AtualizarUsuarioDTO dto)
        {
            var usuario = await _usuarioService.AtualizarUsuario(dto);
            return Ok(usuario);
        }

        [HttpDelete("DeleteUser")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var usuario = await _usuarioService.DeletarUsuario(id);
            return Ok(usuario);
        }
    }
}
