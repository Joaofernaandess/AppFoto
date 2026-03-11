using VendasFotoFC.Models;

Jogador Ronaldinho = new Jogador();
Ronaldinho.Id = 1;
Ronaldinho.Nome = "Ronaldinho";
Ronaldinho.Senha = "drible123";
Ronaldinho.Email = "bruxo@gmail.com";

Foto Fotoamistoso = new Foto();
Fotoamistoso.JogadorId = 1;
Fotoamistoso.Valor = 25.20;
Fotoamistoso.Jogo = "amigos ronaldinho x amigos do penta";

Console.WriteLine("---FOTOS JOGO---");
Console.WriteLine("Jogador cadastrado: " + Ronaldinho.Nome);