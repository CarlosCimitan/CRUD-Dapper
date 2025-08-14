using CRUDDapper.Model;

namespace CRUDDapper.Repositories
{
    public interface IUsuarioRepository
    {
        Task<ResponseModel<List<Usuarios>>> ObterTodos();
        Task<ResponseModel<Usuarios>> ObterPorId(int id);
        Task<Usuarios> CriarUsuario(Usuarios usuario);
        Task<Usuarios> AtualizarUsuario(Usuarios usuario);
        Task<ResponseModel<bool>> DeletarUsuario(int id);
        Task<bool> EmailExiste(string email);
    }
}
