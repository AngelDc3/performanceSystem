using System;
using System.Collections.Generic;
using performanceSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace performanceSystem.Data
{
    public class TareaDao : ITareaDao
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=performSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30;";

        public IEnumerable<Tarea> GetAll()
        {
            var list = new List<Tarea>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT ID_Tarea, Titulo, Descripcion, Prioridad, ID_Proyecto, ID_UsuarioAsignado, ID_Categoria, ID_Estado FROM Tareas";
                cmd.CommandType = CommandType.Text;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var t = new Tarea
                        {
                            Id = rdr.IsDBNull(rdr.GetOrdinal("ID_Tarea")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Tarea")),
                            Titulo = rdr.IsDBNull(rdr.GetOrdinal("Titulo")) ? string.Empty : rdr.GetString(rdr.GetOrdinal("Titulo")),
                            Descripcion = rdr.IsDBNull(rdr.GetOrdinal("Descripcion")) ? string.Empty : rdr.GetString(rdr.GetOrdinal("Descripcion")),
                            Prioridad = rdr.IsDBNull(rdr.GetOrdinal("Prioridad")) ? "Media" : rdr.GetString(rdr.GetOrdinal("Prioridad")),
                            ProyectoId = rdr.IsDBNull(rdr.GetOrdinal("ID_Proyecto")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Proyecto")),
                            UsuarioAsignadoId = rdr.IsDBNull(rdr.GetOrdinal("ID_UsuarioAsignado")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_UsuarioAsignado")),
                            CategoriaId = rdr.IsDBNull(rdr.GetOrdinal("ID_Categoria")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Categoria")),
                            EstadoId = rdr.IsDBNull(rdr.GetOrdinal("ID_Estado")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Estado"))
                        };
                        list.Add(t);
                    }
                }
            }
            return list;
        }

        public Tarea? GetById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT ID_Tarea, Titulo, Descripcion, Prioridad, ID_Proyecto, ID_UsuarioAsignado, ID_Categoria, ID_Estado FROM Tareas WHERE ID_Tarea = @Id";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new Tarea
                        {
                            Id = rdr.IsDBNull(rdr.GetOrdinal("ID_Tarea")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Tarea")),
                            Titulo = rdr.IsDBNull(rdr.GetOrdinal("Titulo")) ? string.Empty : rdr.GetString(rdr.GetOrdinal("Titulo")),
                            Descripcion = rdr.IsDBNull(rdr.GetOrdinal("Descripcion")) ? string.Empty : rdr.GetString(rdr.GetOrdinal("Descripcion")),
                            Prioridad = rdr.IsDBNull(rdr.GetOrdinal("Prioridad")) ? "Media" : rdr.GetString(rdr.GetOrdinal("Prioridad")),
                            ProyectoId = rdr.IsDBNull(rdr.GetOrdinal("ID_Proyecto")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Proyecto")),
                            UsuarioAsignadoId = rdr.IsDBNull(rdr.GetOrdinal("ID_UsuarioAsignado")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_UsuarioAsignado")),
                            CategoriaId = rdr.IsDBNull(rdr.GetOrdinal("ID_Categoria")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Categoria")),
                            EstadoId = rdr.IsDBNull(rdr.GetOrdinal("ID_Estado")) ? 0 : rdr.GetInt32(rdr.GetOrdinal("ID_Estado"))
                        };
                    }
                }
            }
            return null;
        }

        public void Create(Tarea tarea)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Tareas (Titulo, Descripcion, Prioridad, ID_Proyecto, ID_UsuarioAsignado, ID_Categoria, ID_Estado)
                                    VALUES (@Titulo, @Descripcion, @Prioridad, @ProyectoId, @UsuarioAsignadoId, @CategoriaId, @EstadoId);
                                    SELECT SCOPE_IDENTITY();";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Titulo", (object?)tarea.Titulo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Descripcion", (object?)tarea.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Prioridad", (object?)tarea.Prioridad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProyectoId", tarea.ProyectoId);
                cmd.Parameters.AddWithValue("@UsuarioAsignadoId", tarea.UsuarioAsignadoId);
                cmd.Parameters.AddWithValue("@CategoriaId", tarea.CategoriaId);
                cmd.Parameters.AddWithValue("@EstadoId", tarea.EstadoId);
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int newId))
                {
                    tarea.Id = newId;
                }
            }
        }

        public void Update(Tarea tarea)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"UPDATE Tareas SET Titulo = @Titulo, Descripcion = @Descripcion, Prioridad = @Prioridad,
                                    ID_Proyecto = @ProyectoId, ID_UsuarioAsignado = @UsuarioAsignadoId, ID_Categoria = @CategoriaId, ID_Estado = @EstadoId
                                    WHERE ID_Tarea = @Id";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Titulo", (object?)tarea.Titulo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Descripcion", (object?)tarea.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Prioridad", (object?)tarea.Prioridad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProyectoId", tarea.ProyectoId);
                cmd.Parameters.AddWithValue("@UsuarioAsignadoId", tarea.UsuarioAsignadoId);
                cmd.Parameters.AddWithValue("@CategoriaId", tarea.CategoriaId);
                cmd.Parameters.AddWithValue("@EstadoId", tarea.EstadoId);
                cmd.Parameters.AddWithValue("@Id", tarea.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Tareas WHERE ID_Tarea = @Id";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
