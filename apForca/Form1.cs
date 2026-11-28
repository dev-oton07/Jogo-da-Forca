using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace apListaLigada
{
    public partial class FrmForca : Form
    {
        ListaDupla<Palavra> lista1;
        const int duracaoPartidaEmSegundos = 120; // Tempo da partida (em segundos)
        int tempoRestante = duracaoPartidaEmSegundos;
        bool partidaEmAndamento = false;
        string palavraSecreta = "";   // palavra sorteada na partida atual (em maiúsculas)
        string dicaSecreta = "";      // dica da palavra sorteada

        public FrmForca()
        {
            InitializeComponent();

            // Oculta todas as partes do boneco no início
            EsconderBoneco();

            // Mostra as partes da forca
            forca_13.Visible = true;
            forca_3.Visible = true;
            forca_1.Visible = true;
            forca_2.Visible = true;
            forca_5.Visible = true;
            forca_8.Visible = true;
            forca_9.Visible = true;

        }


        private void FazerLeitura(ref ListaDupla<Palavra> qualLista)
        {
            qualLista = new ListaDupla<Palavra>();  // instanciar a lista de palavras e dicas

            if (dlgAbrir.ShowDialog() == DialogResult.OK)  // usuário pressionou botão Abrir?
            {
                int linhasIgnoradas = 0;
                using (StreamReader arquivo = new StreamReader(dlgAbrir.FileName)) // pedir ao usuário o nome do arquivo de entrada
                {
                    while (!arquivo.EndOfStream)  // enquanto não acabou o arquivo
                    {
                        string linha = arquivo.ReadLine();
                        if (string.IsNullOrWhiteSpace(linha))
                            continue;   // linha em branco (ex.: final do arquivo) não é registro

                        try
                        {
                            Palavra palavraInserida = new Palavra(linha); // para cada linha, criar um objeto da classe de Palavra e Dica
                            // Inserção em ordem: Existe() só funciona corretamente em lista ordenada
                            qualLista.InserirEmOrdem(palavraInserida);
                        }
                        catch (Exception)
                        {
                            linhasIgnoradas++;  // linha fora do formato (palavra muito curta/longa)
                        }
                    }
                }

                if (linhasIgnoradas > 0)
                    MessageBox.Show($"{linhasIgnoradas} linha(s) fora do formato foram ignoradas na leitura.");
            }
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (txtPalavra.Text != "" && txtDica.Text != "") // se o usuário digitou palavra e dica:
            {
                try
                {
                    var novaPalavra = new Palavra(txtPalavra.Text, txtDica.Text); // criar objeto da classe Palavra e Dica para busca
                    if (!lista1.InserirEmOrdem(novaPalavra)) // tentar incluir em ordem esse objeto na lista1
                        MessageBox.Show("Palavra ja inserida."); // se não incluiu (já existe) avisar o usuário
                    else
                        MessageBox.Show("Palavra incluida em ordem.");
                    lista1.Existe(novaPalavra);  // posiciona o registro atual na palavra (nova ou já existente)
                    ExibirRegistroAtual();
                }
                catch (Exception erro)
                {
                    MessageBox.Show(erro.Message);  // ex.: palavra com menos de 3 letras
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtPalavra.Text != "")   // se a palavra digitada não é vazia:
            {
                try
                {
                    var palavraProc = new Palavra(txtPalavra.Text, " "); // criar um objeto da classe de Palavra e Dica para busca
                    if (!lista1.Existe(palavraProc))// se a palavra existe na lista1, posicionar o ponteiro atual nesse nó e exibir o registro atual
                        MessageBox.Show("Palavra não encontrada!"); // senão, avisar usuário que a palavra não existe
                    else
                        ExibirRegistroAtual(); // exibir o nó atual
                }
                catch (Exception erro)
                {
                    MessageBox.Show(erro.Message);
                }
            }

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (txtPalavra.Text != "") //verifica se o nó é valido
            {
                // para o nó atualmente visitado e exibido na tela:

                // perguntar ao usuário se realmente deseja excluir essa palavra e dica

                var result = MessageBox.Show(  // perguntar ao usuário se realmente deseja excluir essa palavra e dica
                    $"Tem certeza que deseja remover a palavra {txtPalavra.Text.Trim()} e a dica {txtDica.Text}?", //mensagem de questionamento
                    "Deseja Excluir?", //titulo da mensagem
                    MessageBoxButtons.YesNo, //opções de resposta
                    MessageBoxIcon.Question //icone de pergunta
                    );
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // se sim, remover o nó atual da lista duplamente ligada
                        if (lista1.Remover(new Palavra(txtPalavra.Text, "-")))
                        {
                            // Existe() (chamado em Remover) deixou NumeroDoNoAtual no índice removido:
                            // o registro seguinte ocupa essa posição (ou o último, se removeu o final)
                            if (!lista1.EstaVazia)
                                lista1.PosicionarEm(Math.Min(lista1.NumeroDoNoAtual, lista1.QuantosNos - 1));
                        }
                        else
                            MessageBox.Show("Palavra não encontrada!");
                    }
                    catch (Exception erro)
                    {
                        MessageBox.Show(erro.Message);
                    }
                }
                ExibirRegistroAtual(); // exibir o registro atual (ou limpar a tela se a lista ficou vazia)
            }
        }
        private void FrmForca_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (dlgSalvar.ShowDialog() == DialogResult.OK) // solicitar ao usuário que escolha o arquivo de saída
            {
                lista1.GravarDados(dlgSalvar.FileName); // percorrer a lista ligada e gravar seus dados no arquivo de saída
            }

        }

        private void ExibirDados(ListaDupla<Palavra> aLista, ListBox lsb, Direcao qualDirecao)
        {
            lsb.Items.Clear();
            var dadosDaLista = aLista.Listagem(qualDirecao);
            foreach (Palavra palavra in dadosDaLista)
                lsb.Items.Add(palavra);
        }

        private void tabControl1_Enter(object sender, EventArgs e)
        {
            rbFrente.PerformClick();
        }



        private void FrmForca_Load(object sender, EventArgs e)
        {
            FazerLeitura(ref lista1);   // fazer a leitura do arquivo escolhido pelo usuário e armazená-lo na lista1
            lista1.PosicionarNoInicio();// posicionar o ponteiro atual no início da lista duplamente ligada
            ExibirRegistroAtual();       // Exibir o Registro Atual
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            lista1.PosicionarNoInicio(); // posicionar o ponteiro atual no início da lista duplamente ligada
            ExibirRegistroAtual();       // Exibir o Registro Atual
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            lista1.Retroceder();// Retroceder o ponteiro atual para o nó imediatamente anterior 
            ExibirRegistroAtual(); // Exibir o Registro Atual
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            lista1.Avancar(); // Retroceder o ponteiro atual para o nó seguinte
            ExibirRegistroAtual(); // Exibir o Registro Atual
        }

        private void btnFim_Click(object sender, EventArgs e)
        {
            lista1.PosicionarNoFinal(); // posicionar o ponteiro atual no último nó da lista 
            ExibirRegistroAtual(); // Exibir o Registro Atual
        }

        private void ExibirRegistroAtual()
        {

            if (!lista1.EstaVazia) // se a lista não está vazia:
            {
                // acessar o nó atual e exibir seus campos em txtDica e txtPalavra
                var palavraAtual = lista1[lista1.NumeroDoNoAtual];
                txtPalavra.Text = palavraAtual.TxtPalavra.Trim();
                txtDica.Text = palavraAtual.TxtDica;

                slRegistro.Text = $"Registro: {lista1.NumeroDoNoAtual + 1}/{lista1.QuantosNos}"; // atualizar no status bar o número do registro atual / quantos nós na lista
            }
            else
            {
                txtPalavra.Text = "";
                txtDica.Text = "";
                slRegistro.Text = "Registro: 0/0";
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // alterar a dica e guardar seu novo valor no nó exibido

            if (txtDica.Text != "") // se o txtDica não está vazio
            {
                lista1[lista1.NumeroDoNoAtual].TxtDica = txtDica.Text;

                ExibirRegistroAtual();
            }
        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void rbTras_CheckedChanged(object sender, EventArgs e)
        {
            ExibirDados(lista1, lsbDados, Direcao.paraTras);
        }

        private void rbFrente_CheckedChanged(object sender, EventArgs e)
        {
            ExibirDados(lista1, lsbDados, Direcao.paraFrente);
        }














        private void EsconderBoneco()
        {
            cabecaNaoMorta.Visible = false;
            queixo.Visible = false;
            corpo.Visible = false;
            maoEsquerda.Visible = false;
            maoDireita.Visible = false;
            pelvis.Visible = false;
            peEsquerdo.Visible = false;
            peDireito.Visible = false;
        }

        private void iniciar_btn_Click(object sender, EventArgs e)
        {
            if (lista1 == null || lista1.EstaVazia)
            {
                MessageBox.Show("Não há palavras carregadas. Reinicie o programa e escolha o arquivo de palavras.");
                return;
            }

            // Reinicia o estado da partida anterior
            pontos = 0;
            erros = 0;
            pontos_lbl.Text = "0";
            erros_lbl.Text = "0";
            dica_lbl.Text = "";
            EsconderBoneco();
            foreach (Button botaoLetra in tpForca.Controls.OfType<Button>().Where(b => b.Name.EndsWith("_btn")))
                botaoLetra.Enabled = true;   // reabilita o teclado

            if (dica_chk.Checked)
            {
                dica_chk.Checked = false;
            }

            tpCadastro.Enabled = false;
            tpListagem.Enabled = false;

            Random random = new Random();
            int indicePalavraRandom = random.Next(lista1.QuantosNos);
            lista1.PosicionarEm(indicePalavraRandom);
            // Guarda a palavra e a dica da partida: a navegação da lista não deve trocar a palavra durante o jogo
            palavraSecreta = lista1.Atual.Info.TxtPalavra.Trim().ToUpper();
            dicaSecreta = lista1.Atual.Info.TxtDica;

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.ReadOnly = true; // Impedir edição direta
            dataGridView1.ColumnCount = palavraSecreta.Length;
            dataGridView1.RowHeadersVisible = false; // Esconder cabeçalho da linha
            dataGridView1.ColumnHeadersVisible = false; // Esconder cabeçalho da coluna

            for (int i = 0; i < palavraSecreta.Length; i++)
            {
                dataGridView1.Columns[i].Name = "" + i;
            }
            btn_Iniciar.Enabled = false;

            // O cronômetro começa junto com a partida
            partidaEmAndamento = true;
            tempoRestante = duracaoPartidaEmSegundos;
            tempo_lbl.Text = tempoRestante.ToString() + "s";
            tmrTempo.Interval = 1000;
            tmrTempo.Start();
        }
        int pontos = 0;
        int erros = 0;

        private void Pontuou(int x)
        {
            pontos += x;
            pontos_lbl.Text = $"{pontos}";

        }
        private void Errou(int y)
        {
            erros += y;
            erros_lbl.Text = $"{erros}";
            // Mostrar parte da forca correspondente ao erro
            if (erros > 0 && erros <= 8)
            {
                switch (erros)
                {
                    case 1: cabecaNaoMorta.Visible = true; break;
                    case 2: queixo.Visible = true; break;
                    case 3: corpo.Visible = true; break;
                    case 4: maoDireita.Visible = true; break;
                    case 5: maoEsquerda.Visible = true; break;
                    case 6: pelvis.Visible = true; break;
                    case 7: peDireito.Visible = true; break;
                    case 8: peEsquerdo.Visible = true; break;
                }

            }

            // Verificar condição de derrota por erros
            if (erros >= 8)
            {
                FinalizarPartida("Você perdeu");
            }

        }

        // Encerra a partida (vitória ou derrota): para o cronômetro, avisa o jogador e libera a tela
        private void FinalizarPartida(string mensagem)
        {
            tmrTempo.Stop();
            partidaEmAndamento = false;   // antes do MessageBox, que é modal

            MessageBox.Show(mensagem);

            tpCadastro.Enabled = true;
            tpListagem.Enabled = true;
            btn_Iniciar.Enabled = true;
            erros_lbl.Text = "";
            dica_lbl.Text = "";
            pontos_lbl.Text = "";
        }

        private bool Ganhou()
        {
            for (int i = 0; i < dataGridView1.ColumnCount; i++)
            {
                var cellValue = dataGridView1.Rows[0].Cells[i].Value;
                if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                {
                    return false; // Se alguma célula estiver vazia, a palavra ainda não foi completada
                }
            }

            return true; // Todas as células estão preenchidas
        }

        private void Letra_Click(object sender, EventArgs e)
        {
            if (!partidaEmAndamento)
                return;   // letras só valem durante a partida

            Button botaoClicado = sender as Button;
            botaoClicado.Enabled = false; // Desabilitar botão após clique
            char letra = botaoClicado.Text.ToUpper()[0]; // Pegar a letra (já está em maiúscula nos botões)
            bool acertouLetra = false;
            for (int i = 0; i < palavraSecreta.Length; i++)
            {
                // Compara a letra clicada com a letra na palavra (já maiúscula)
                if (palavraSecreta[i] == letra)
                {
                    if (dataGridView1 != null) dataGridView1.Rows[0].Cells[i].Value = letra.ToString();
                    acertouLetra = true;
                }
            }

            if (acertouLetra)
            {
                Pontuou(1); // Ganha 1 ponto por letra correta (primeira vez)
                if (Ganhou() == true)
                {
                    FinalizarPartida("Parabens você acertou");
                }// Verificar condição de vitória
            }
            else
            {
                Pontuou(-1); // Perde 1 ponto por erro
                Errou(1);
            }
        }

        private void dica_chk_CheckedChanged(object sender, EventArgs e)
        {
            if (dica_chk.Checked)
            {
                if (!partidaEmAndamento)
                {
                    dica_chk.Checked = false;   // a dica só existe durante a partida
                    return;
                }
                dica_lbl.Text = dicaSecreta;    // o cronômetro já está correndo desde o início da partida
            }
        }

        private void tmrTempo_Tick(object sender, EventArgs e)
        {
            tempoRestante--; // Para o tempo ir diminuindo a cada segundo
            tempo_lbl.Text = tempoRestante.ToString() + "s";

            if (tempoRestante <= 0) // Tempo esgotado: o jogador perde a partida
            {
                tempo_lbl.Text = "Tempo esgotado!";
                FinalizarPartida($"Tempo esgotado! Você perdeu. A palavra era: {palavraSecreta}");
            }
        }
    }
}
