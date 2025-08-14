using CRUDDapper.DTOs;
using CRUDDapper.Model;

namespace CRUDDapper.Services
{
    public interface IUsuarioService
    {
        Task<ResponseModel<List<Usuarios>>> ObterTodos();
        Task<ResponseModel<Usuarios>> ObterPorId(int id);
        Task<ResponseModel<CriarUsuarioDto>> CriarUsuario(CriarUsuarioDto dto);
        Task<ResponseModel<AtualizarUsuarioDTO>> AtualizarUsuario(AtualizarUsuarioDTO dto);
        Task<ResponseModel<bool>> DeletarUsuario(int id);
    }
}
