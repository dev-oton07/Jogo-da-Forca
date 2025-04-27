using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Palavra : IComparable<Palavra>, IRegistro
{
  // mapeamento dos campos da linha de dados do arquivo (registro de Palavra)
  const int tamanhoPalavra = 30;
  const int inicioPalavra = 0;
  const int inicioDica = inicioPalavra + tamanhoPalavra;
  

  // atributos da classe Palavra:
  string txtPalavra, dica;


  public string TxtPalavra    // propriedade 
  {
    get => txtPalavra;
    set
    {
      if (txtPalavra.Length >= 3 && txtPalavra.Length  <= 30)
         txtPalavra = value.PadLeft(tamanhoPalavra, '0').Substring(0, tamanhoPalavra);
      else if(txtPalavra.Length < 3)
        throw new Exception("Palavra muito pequena, insira no minimo 3 caracteres");
            else if(txtPalavra.Length > 30)
            {
                throw new Exception("Palavra muito grande, insira no maximo 30 caracteres");
            }
    }
  }

  public string TxtDica 
  { 
    get => dica;
    set
    {
      if (dica.Length >= 3)
        dica = value.PadRight(inicioDica, ' ').Substring(0, inicioDica);
      else
        throw new Exception("Dica muito pequena, insira uma dica com pelo menos 3 caracteres");
    }
  }
  

  public Palavra(string linhaDeDados)
  {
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