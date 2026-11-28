using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Palavra : IComparable<Palavra>, IRegistro
{
  // mapeamento dos campos da linha de dados do arquivo (registro de Palavra)
  const int tamanhoPalavra = 29;
  const int inicioPalavra = 0;
  const int inicioDica = inicioPalavra + tamanhoPalavra;
    
  

  // atributos da classe Palavra:
  string txtPalavra, dica;


  public string TxtPalavra    // propriedade 
  {
    get => txtPalavra;
    set
    {
      // normaliza (sem espaços nas pontas, minúscula) para "Gato" e "gato" serem a mesma palavra
      string palavraNormalizada = (value ?? "").Trim().ToLower();

      if (palavraNormalizada.Length < 3)
        throw new Exception("Palavra muito pequena, insira no minimo 3 caracteres");
      if (palavraNormalizada.Length > tamanhoPalavra)
        throw new Exception($"Palavra muito grande, insira no maximo {tamanhoPalavra} caracteres");

      txtPalavra = palavraNormalizada.PadRight(tamanhoPalavra, ' ');
    }
  }

  public string TxtDica 
  { 
    get => dica;
    set
    {
      dica = value ?? "";
    }
  }
  

  public Palavra(string linhaDeDados)
  {
    // completa linhas curtas para não estourar o Substring
    linhaDeDados = linhaDeDados.PadRight(inicioDica);
    TxtPalavra = linhaDeDados.Substring(inicioPalavra, tamanhoPalavra);
    TxtDica = linhaDeDados.Substring(inicioDica);
    
  }
  public Palavra(string txtPalavra, string dica)
  {
    TxtPalavra = txtPalavra;
    TxtDica = dica;
    
  }

  public int CompareTo(Palavra outraPalavra)
  {
    return this.txtPalavra.CompareTo(outraPalavra.txtPalavra);
  }
  public override string ToString()
  {
    return txtPalavra + " " + dica;
  }

  public string FormatoDeArquivo()
  {
    return $"{txtPalavra}{dica}";
  }

  

}