using CRUDDapper.Data;
using CRUDDapper.Model;
using Dapper;
using System.Collections.Generic;

namespace CRUDDapper.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DapperContext _context;

        public UsuarioRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel<List<Usuarios>>> ObterTodos()
        {
            ResponseModel<List<Usuarios>> response = new ResponseModel<List<Usuarios>>();

            try
            {
                var sql = "select * from CRUDDapper.Usuarios";

                using var connection = _context.createConnection();

                var usuarios = await connection.QueryAsync<Usuarios>(sql);

                response.Data = usuarios.ToList();
                response.Message = "Usuarios Encontrados";

                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ResponseModel<Usuarios>> ObterPorId(int id)
        {
            ResponseModel<Usuarios> response = new ResponseModel<Usuarios>();
            try
            {
                var sql = "Select * from CRUDDapper.Usuarios where Id = @id";
                using var connection = _context.createConnection();

                var usuario = await connection.QueryFirstOrDefaultAsync<Usuarios>(sql, new { Id = id });

                response.Data = usuario;
                response.Message = "Usuario encontrado";
                return response;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<Usuarios> CriarUsuario(Usuarios usuario)
        {
            var sql = @"insert into CRUDDapper.Usuarios (Name, Email, Active)
                            output inserted.*
                            Values(@Name, @Email, @Active);
                            ";

            using var connection = _context.createConnection();

            var usuarioCriado = await connection.QueryFirstOrDefaultAsync<Usuarios>(sql, usuario);

            return usuarioCriado;
        }

        public async Task<Usuarios> AtualizarUsuario(Usuarios usuario)
        {
            var sql = @"update CRUDDapper.Usuarios 
                            set Name = @Name,
                                Email = @Email,
                                Active = @Active
                            OUTPUT INSERTED.*
                            where Id = @Id;";

            using var connection = _context.createConnection();

            var usuarioAtualizado = await connection.QueryFirstOrDefaultAsync<Usuarios>(sql, usuario);

            return usuarioAtualizado;
        }

        public async Task<ResponseModel<bool>> DeletarUsuario(int id)
        {
            ResponseModel<bool> response = new ResponseModel<bool>();

            try
            {
                var sql = @"update CRUDDapper.Usuarios
                            set Active = 0
                            where Id = @Id ";

                using var connection = _context.createConnection();

                var linhasAfetadas = await connection.ExecuteAsync(sql, new { Id = id });

                response.Data = true;
                response.Message = "Usuario deletado";

                return response;

            }
            catch (Exception ex)
            {
                response.Data = false;
                response.Message = ex.Message;

                return response;
            }
        }

        public async Task<bool> EmailExiste(string email)
        {
            try
            {
                var sql = @"select count(1)
                        FROM CRUDDapper.Usuarios 
                        WHERE Email = @Email";

                using var connection = _context.createConnection();

                var count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });

                return count > 0;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
