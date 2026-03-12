using Microsoft.Data.SqlClient;
using VendasFotoFC.Models; 

namespace VendasFotoFC;

public class FotoRepository
{
    // CRUD

    private readonly string _connectionString = "Server=localhost;Database=VendasFotosDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public void CadastrarFoto(Foto foto)
    {
        string sql = 
        @"INSERT INTO Foto (JogadorId, Valor, Jogo, FotoComprada, ArquivoFoto) 
        VALUES (@JogadorID, @Valor, @Jogo, @FotoComprada, @ArquivoFoto)";

        using (SqlConnection  conexao = new SqlConnection(_connectionString))
        {
            using (SqlCommand comando = new SqlCommand(_connectionString))
            {
                cmd.Parameters.AddWithValue("JogadorId", foto.JogadorId);
                cmd.Parameters.AddWithValue("Valor", foto.Valor);
                cmd.Parameters.AddWithValue("Jogo", foto.Jogo);
                cmd.Parameters.AddWithValue("FotoComprada", foto.FotoComprada);
                cmd.Parameters.AddWithValue("ArquivoFoto", foto.ArquivoFoto);

                conexao.Open();
                comando.ExecuteNonQuery();
            }
        }
    }
}