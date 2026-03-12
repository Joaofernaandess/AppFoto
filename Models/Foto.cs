namespace VendasFotoFC.Models;

public class Foto
{
    public int JogadorId { get; set; }
    public decimal Valor { get; set; }
    public string? Jogo { get; set; }
    public bool FotoComprada { get; set; }
    public string ArquivoFoto { get; set; }
}