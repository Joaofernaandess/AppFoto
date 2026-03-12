using System;
using VendasFotoFC.Models;
using VendasFotoFC.Repositories;

namespace VendasFotoFC.Services;

public class FotoService
{
    private readonly FotoRepository _repositorio;

    public FotoService()
    {
        _repositorio = new FotoRepository();
    }

    public void CadastrarFotoNova(Foto foto)
    {
        foto.FotoComprada = false;

        if (string.IsNullOrWhiteSpace(foto.ArquivoFoto)) 
        {
            Console.WriteLine("Adicione um arquivo de imagem");
            return;
        }

        _repositorio.CadastrarFoto(foto);
        Console.WriteLine("Cadastrado");

    }
}