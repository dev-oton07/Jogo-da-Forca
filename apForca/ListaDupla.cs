using System;
using System.Collections.Generic;
using System.IO;

public enum Direcao { paraFrente, paraTras };

public class ListaDupla<Dado> 
             where Dado : IComparable<Dado>, IRegistro
{
  NoDuplo<Dado> primeiro, ultimo, 
                atual,anterior;   // é usado para percorrer a lista e mostrar
                                  // o nó que está sendo visitado a cada momento
  int quantosNos;
  int numeroDoNoAtual;    // "índice" do nó apontado por atual

  public void PosicionarNoInicio()
  {
        atual = primeiro;
        numeroDoNoAtual = 0;
    }

  public void PosicionarNoFinal()
  {
        atual = ultimo;
        numeroDoNoAtual = quantosNos - 1;
    }

  public void Avancar()
  {
        if (atual == null)
            PosicionarEm(numeroDoNoAtual);  // Existe() pode ter deixado atual nulo

        if (atual != ultimo)
        {
            atual = atual.Prox;
            numeroDoNoAtual++;
        }
    }

  public void Retroceder()
  {
        if (atual == null)
            PosicionarEm(numeroDoNoAtual);  // Existe() pode ter deixado atual nulo

        if (atual != primeiro)
        {
            atual = atual.Ant;
            numeroDoNoAtual--;
        }
    }

  public void PosicionarEm(int indice)
  {
        // fica para vocês fazerem

        if (indice >= 0 && indice < quantosNos) // verificar se indice é válido 
        {
            // se for valido:
            atual = primeiro; //    atual aponta o primeiro nó;
            numeroDoNoAtual = 0;

            while (numeroDoNoAtual != indice) //percorre "indice" nós com o ponteiro atual sequencial
            {
                atual = atual.Prox;
                numeroDoNoAtual += 1;
            }
            numeroDoNoAtual = indice;
        } 
    }

  public Dado this[int indice]
  {
    get
    {
      PosicionarEm(indice);
      return atual.Info;
    }
    set
    {
      PosicionarEm(indice);
      atual.Info = value;
    }
  }

  public List<Dado> Listagem(Direcao qualDirecao)
  {
    var dados = new List<Dado>();
    // usa um ponteiro local para não alterar o nó atual (usado na navegação da tela)
    NoDuplo<Dado> noVisitado;
    if (qualDirecao == Direcao.paraFrente)
    {
      noVisitado = primeiro;     // posiciona ponteiro de percurso no 1o nó
      while (noVisitado != null) // enquanto houver nós a visitar
      {
        dados.Add(noVisitado.Info);  // inclui no listbox os dados do nó visitado agora
        noVisitado = noVisitado.Prox; // avança o ponteiro de percurso para o nó seguinte
      }
    }
    else
    {
      noVisitado = ultimo;       // posiciona ponteiro de percurso no último nó
      while (noVisitado != null) // enquanto houver nós a visitar
      {
        dados.Add(noVisitado.Info);  // inclui no listbox os dados do nó visitado agora
        noVisitado = noVisitado.Ant; // retrocede o ponteiro de percurso para o nó anterior
      }
    }
    return dados;
  }

  public ListaDupla()
  {
    primeiro = ultimo = atual = anterior = null;
    quantosNos = numeroDoNoAtual = 0;
  }

  public bool EstaVazia
  {
    get => primeiro == null;
  }
  public NoDuplo<Dado> Primeiro
  {
    get => primeiro;
  }
  public NoDuplo<Dado> Ultimo
  {
    get => ultimo;
  }
  public int QuantosNos
  {
    get => quantosNos;
  }

  public void InserirAntesDoInicio(Dado novoDado)
  {
    var novoNo = new NoDuplo<Dado>(novoDado);

    if (EstaVazia)
       ultimo = novoNo;
    else
       primeiro.Ant = novoNo;   // o antigo primeiro passa a apontar para trás, para o novo nó

    novoNo.Prox = primeiro;
    primeiro    = novoNo;
    anterior = null;
    quantosNos++;
  }

  public void InserirAposFim(Dado novoDado)
  {
    var novoNo = new NoDuplo<Dado>(novoDado);

    if (EstaVazia)
    {
         primeiro = novoNo;
         anterior = null;
    }
    else
    {
        ultimo.Prox = novoNo;
        novoNo.Ant = ultimo;
    }

    ultimo = novoNo;
    quantosNos++;
  }

  public bool Existe(Dado outroProcurado)
  {
    anterior = null;
    atual = primeiro;

    //	Em seguida, é verificado se a lista está vazia. Caso esteja, é
    //	retornado false ao local de chamada, indicando que a chave não foi
    //	encontrada, e atual e anterior ficam valendo null
    if (EstaVazia)
       return false;
 
    // a lista não está vazia, possui nós
    // dado procurado é menor que o primeiro dado da lista:
    // portanto, dado procurado não existe
    if (outroProcurado.CompareTo(primeiro.Info) < 0)
       return false;

    // dado procurado é maior que o último dado da lista:
    // portanto, dado procurado não existe
    if (outroProcurado.CompareTo(ultimo.Info) > 0)
    {
      anterior = ultimo;
      atual = null;
      return false;
    }

    //	caso não tenha sido definido que a chave está fora dos limites de 
    //	chaves da lista, vamos procurar no seu interior
    //	o apontador atual indica o primeiro nó da lista e consideraremos que
    //	ainda não achou a chave procurada nem chegamos ao final da lista
    bool achou = false;
    bool fim = false;
    int indice = 0;   // posição (0, 1, 2...) do nó atual durante a busca

    //	repete os comandos abaixo enquanto não achou o RA nem chegou ao
    //	final da pesquisa
    while (!achou && !fim)
      // se o apontador atual vale null, indica final físico da lista
      if (atual == null)
         fim = true;
      // se não chegou ao final da lista, verifica o valor da chave atual
      else
        // verifica igualdade entre chave procurada e chave do nó atual
        if (outroProcurado.CompareTo(atual.Info) == 0)
           achou = true;
        else
          // se chave atual é maior que a procurada, significa que
          // a chave procurada não existe na lista ordenada e, assim,
          // termina a pesquisa indicando que não achou. Anterior
          // aponta o nó anterior ao atual, que foi acessado na
          // última repetição
          if (atual.Info.CompareTo(outroProcurado) > 0)
             fim = true;
          else
          {
            // se não achou a chave procurada nem uma chave > que ela,
            // então a pesquisa continua, de maneira que o apontador
            // anterior deve apontar o nó atual e o apontador atual
            // deve seguir para o nó seguinte
            anterior = atual;
            atual = atual.Prox;
            indice++;
          }

    // por fim, caso a pesquisa tenha terminado, o apontador atual
    // aponta o nó onde está a chave procurada, caso ela tenha sido
    // encontrada, ou aponta o nó onde ela deveria estar para manter a
    // ordenação da lista. O apontador anterior aponta o nó anterior
    // ao atual
    if (achou)
       numeroDoNoAtual = indice;  // mantém o índice coerente com o nó encontrado

    return achou;   // devolve o valor da variável achou, que indica
  }

  public NoDuplo<Dado> Atual => atual;

  public int NumeroDoNoAtual { get => numeroDoNoAtual; set => numeroDoNoAtual = value; }

  public bool InserirEmOrdem(Dado dados)
  {
    if (Existe(dados))     // Existe() configura anterior e atual
      return false;
    
    // aqui temos certeza de que a chave não existe
    // guardaremos os dados no novo nó
    if (EstaVazia)                  // se a lista está vazia, então o 	
      InserirAntesDoInicio(dados);  // dado ficará como primeiro da lista
    else
        // testa se nova chave < primeira chave
        if (anterior == null)
          InserirAntesDoInicio(dados); // liga novo nó antes do primeiro
        else
          // testa se nova chave > última chave
          if (atual == null)
            InserirAposFim(dados);
          else
            InserirNoMeio(dados);  // insere entre os nós anterior e atual
      
    return true;  // conseguiu incluir pois não é repetido
  }

  private void InserirNoMeio(Dado dados)
  {
    // Existe() encontrou intervalo de inclusão do novo nó (entre anterior e atual)

    var novo = new NoDuplo<Dado>(dados);
    anterior.Prox = novo;   // liga anterior ao novo
    novo.Ant = anterior;
    novo.Prox = atual;      // e novo no atual
    atual.Ant = novo;

    if (anterior == ultimo)  // se incluiu ao final da lista,
       ultimo = novo;        // atualiza o apontador ultimo
    quantosNos++;            // incrementa número de nós da lista     	}	
  }

  public bool Remover(Dado dadoARemover)
  {
    if (EstaVazia)
      return false;

    if (!Existe(dadoARemover))
      return false;

    // aqui sabemos que o nó foi encontrado e o método
    // Existe() configurou os ponteiros atual e anterior
    // para delimitar onde está o nó a ser removido

    if (atual == primeiro)
    {
      primeiro = primeiro.Prox;
      if (primeiro == null)  // removemos o único nó da lista
        ultimo = null;
      else
        primeiro.Ant = null;
    }
    else
      if (atual == ultimo)
      {
        anterior.Prox = null;   // desliga o último nó
        ultimo = anterior;
      }
      else     // nó interno a ser excluido
      {
        anterior.Prox = atual.Prox;
        atual.Prox.Ant = anterior;
      }

    quantosNos--;
    return true;
  }

  public void GravarDados(string nomeArq)
  {
    using (var arquivo = new StreamWriter(nomeArq))
    {
      var noVisitado = primeiro;
      while (noVisitado != null)
      {
        arquivo.WriteLine(noVisitado.Info.FormatoDeArquivo());
        noVisitado = noVisitado.Prox;
      }
    }
  }

}
