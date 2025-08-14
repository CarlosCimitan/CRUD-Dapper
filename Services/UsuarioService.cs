using CRUDDapper.DTOs;
using CRUDDapper.Model;
using CRUDDapper.Repositories;

namespace CRUDDapper.Services
{
    public class UsuarioService : IUsuarioService
    {

        private readonly IUsuarioRepository _repos;

        public UsuarioService(IUsuarioRepository repos)
        {
            _repos = repos;
        }

        public async Task<ResponseModel<AtualizarUsuarioDTO>> AtualizarUsuario(AtualizarUsuarioDTO dto)
        {
            ResponseModel<AtualizarUsuarioDTO> response = new ResponseModel<AtualizarUsuarioDTO>();

            try
            {
                if (await _repos.EmailExiste(dto.Email))
                {
                    response.Message = "Já existe um usuário com este e-mail.";
                    return response;
                }

                var usuario = new Usuarios
                {
                    Id = dto.Id,
                    Name = dto.Name,
                    Email = dto.Email
                };

                var usuarioAtualizado = await _repos.AtualizarUsuario(usuario);

                response.Data = dto;
                response.Message = "Usuario atualizado";

                return response ;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }


        public async Task<ResponseModel<CriarUsuarioDto>> CriarUsuario(CriarUsuarioDto dto)
        {
            ResponseModel<CriarUsuarioDto> response = new ResponseModel<CriarUsuarioDto>();
            try
            {
                if (await _repos.EmailExiste(dto.Email))
                {
                    response.Message = "Já existe um usuário com este e-mail.";
                    return response;
                }

                var usuario = new Usuarios
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Active = true
                };

                var usuarioCriado = await _repos.CriarUsuario(usuario);

                response.Data = dto;
                response.Message = "Usuario criado com sucesso";

                return response;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public Task<ResponseModel<bool>> DeletarUsuario(int id) => _repos.DeletarUsuario(id);

        public Task<ResponseModel<Usuarios>> ObterPorId(int id) => _repos.ObterPorId(id);

        public Task<ResponseModel<List<Usuarios>>> ObterTodos() => _repos.ObterTodos();
    }
}
