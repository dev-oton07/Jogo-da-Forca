using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace apListaLigada
{
    public partial class FrmForca : Form
    {
        ListaDupla<Palavra> lista1;
        int tempoRestante = 60; // Tempo para o cronômetro (em segundos)
        private List<PictureBox> listaDeErros;

        public FrmForca()
        {
            InitializeComponent();

            listaDeErros = new List<PictureBox>
            {
                cabecaNaoMorta,
                queixo,
                corpo,
                maoEsquerda,
                maoDireita,
                pelvis,
                peEsquerdo,
                peDireito
            };

            // Oculta todas as partes da forca no início
            cabecaNaoMorta.Visible = false;
            queixo.Visible = false;
            corpo.Visible = false;
            maoEsquerda.Visible = false;
            maoDireita.Visible = false;
            pelvis.Visible = false;
            peEsquerdo.Visible = false;
            peDireito.Visible = false;

            // Mostra as partes da forca
            forca_13.Visible = true;
            forca_3.Visible = true;
            forca_1.Visible = true;
            forca_2.Visible = true;
            forca_5.Visible = true;
            forca_8.Visible = true;
            forca_9.Visible = true;

        }

        private void btnLerArquivo1_Click(object sender, EventArgs e)
        {

        }

        private void FazerLeitura(ref ListaDupla<Palavra> qualLista)
        {
            qualLista = new ListaDupla<Palavra>();  // instanciar a lista de palavras e dicas

            if (dlgAbrir.ShowDialog() == DialogResult.OK)  // usuário pressionou botão Abrir?
            {
                StreamReader arquivo = new StreamReader(dlgAbrir.FileName); // pedir ao usuário o nome do arquivo de entrada
                string linha = "";
                while (!arquivo.EndOfStream)  // enquanto não acabou o arquivo
                {
                    linha = arquivo.ReadLine();
                    Palavra palavraInserida = new Palavra(linha); // para cada linha, criar um objeto da classe de Palavra e Dica
                    qualLista.InserirAposFim(palavraInserida); // e inseri - 0lo no final da lista duplamente ligada
                }
                arquivo.Close();

            }
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (txtPalavra.Text != "" && txtDica.Text != "") // se o usuário digitou palavra e dica:
            {
                var novaPalavra = new Palavra(txtPalavra.Text, txtDica.Text); // criar objeto da classe Palavra e Dica para busca
                if (!lista1.InserirEmOrdem(novaPalavra)) // tentar incluir em ordem esse objeto na lista1
                    MessageBox.Show("Palavra ja inserida."); // se não incluiu (já existe) avisar o usuário
                else
                    MessageBox.Show("Palavra incluida em ordem.");
                ExibirRegistroAtual();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtPalavra.Text != "")   // se a palavra digitada não é vazia:
            {
                var palavraProc = new Palavra(txtPalavra.Text, " "); // criar um objeto da classe de Palavra e Dica para busca
                if (!lista1.Existe(palavraProc))// se a palavra existe na lista1, posicionar o ponteiro atual nesse nó e exibir o registro atual

                    MessageBox.Show("Palavra não encontrada!"); // senão, avisar usuário que a palavra não existe
                else
                    ExibirRegistroAtual(); // exibir o nó atual
            }

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (txtPalavra.Text != "") //verifica se o nó é valido
            {
                // para o nó atualmente visitado e exibido na tela:

                // perguntar ao usuário se realmente deseja excluir essa palavra e dica

                var result = MessageBox.Show(  // perguntar ao usuário se realmente deseja excluir essa palavra e dica
                    $"Tem certeza que deseja remover a palavra {txtPalavra} e a dica {txtDica}?", //mensagem de questionamento
                    "Deseja Excluir?", //titulo da mensagem
                    MessageBoxButtons.YesNo, //opções de resposta
                    MessageBoxIcon.Question //icone de pergunta
                    );
                if (result == DialogResult.Yes)
                {
                    
                    lista1.Remover(new Palavra(txtPalavra.Text, "-")); // se sim, remover o nó atual da lista duplamente ligada e exibir o próximo nó
                }
                else
                    ExibirRegistroAtual(); // se não, manter como está
            }
        }
        private void FrmAlunos_FormClosing(object sender, FormClosingEventArgs e)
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

        private void rbFrente_Click(object sender, EventArgs e)
        {
            
        }

        private void rbTras_Click(object sender, EventArgs e)
        {
            
        }

        private void FrmAlunos_Load(object sender, EventArgs e)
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
                txtPalavra.Text = palavraAtual.TxtPalavra;
                txtDica.Text = palavraAtual.TxtDica;

                slRegistro.Text = $"Registro: {lista1.NumeroDoNoAtual + 1}/{lista1.QuantosNos}"; // atualizar no status bar o número do registro atual / quantos nós na lista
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }

        private void rbTras_CheckedChanged(object sender, EventArgs e)
        {
            ExibirDados(lista1, lsbDados, Direcao.paraTras);
        }

        private void rbFrente_CheckedChanged(object sender, EventArgs e)
        {
            ExibirDados(lista1, lsbDados, Direcao.paraFrente);
        }

        private void tpForca_Click(object sender, EventArgs e)
        {

        }

        private void forca_Click(object sender, EventArgs e)
        {

        }

        private void adivinhe_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void nome_lbl_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cabecaNaoMorta_Click(object sender, EventArgs e)
        {

        }

        private void corpo_Click(object sender, EventArgs e)
        {

        }

        private void maoDireita_Click(object sender, EventArgs e)
        {

        }

        private void peDireito_Click(object sender, EventArgs e)
        {

        }

        private void iniciar_btn_Click(object sender, EventArgs e)
        {
            if (tempoRestante != 60)
            {
                tempoRestante = 60; // Reiniciar o tempo restante para 60 segundos

            }
            if (dica_chk.Checked)
            {
                dica_chk.Checked = false;
            }
            
            tpCadastro.Enabled = false;
            tpListagem.Enabled = false;

            Random random = new Random();
            int indicePalavraRandom = random.Next(lista1.QuantosNos);
            lista1.PosicionarEm(indicePalavraRandom);
            string palavraSelecionada = lista1.Atual.Info.TxtPalavra.Trim().ToUpper();

            
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.ReadOnly = true; // Impedir edição direta
            dataGridView1.ColumnCount = palavraSelecionada.Length;
            dataGridView1.RowHeadersVisible = false; // Esconder cabeçalho da linha
            dataGridView1.ColumnHeadersVisible = false; // Esconder cabeçalho da coluna

            for (int i = 0; i < palavraSelecionada.Length; i++)
            {
                dataGridView1.Columns[i].Name = "" + i;
               
            }
            btn_Iniciar.Enabled = false;
                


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
                MessageBox.Show("Você perdeu");
                tpCadastro.Enabled = false;
                tpListagem.Enabled = false;
                btn_Iniciar.Enabled = true;
                erros_lbl.Text = "";
                dica_lbl.Text = "";
                pontos_lbl.Text = "";
                // Perdeu
                //animação de morte
            }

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
            
            Button botaoClicado = sender as Button;
            string palavraSelecionada = lista1.Atual.Info.TxtPalavra.Trim().ToUpper();
            botaoClicado.Enabled = false; // Desabilitar botão após clique
            char letra = botaoClicado.Text.ToUpper()[0]; // Pegar a letra (já está em maiúscula nos botões)
            bool acertouLetra = false;
            for (int i = 0; i < palavraSelecionada.Length; i++)
            {
                // Compara a letra clicada com a letra na palavra (já sem acentos e maiúscula)
                if (palavraSelecionada[i] == letra)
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
                    tmrTempo.Stop(); // Parar o cronômetro se ganhou
                    MessageBox.Show("Parabens você acertou");
                    tpCadastro.Enabled = false;
                    tpListagem.Enabled = false;
                    btn_Iniciar.Enabled = true;
                    erros_lbl.Text = "";
                    dica_lbl.Text = "";
                    pontos_lbl.Text = "";
                }// Verificar condição de vitória
                
            }
            else
            {
                tmrTempo.Stop(); // Parar o cronômetro se errou
                Pontuou(-1); // Perde 1 ponto por erro
                Errou(1);
            }

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dica_Click(object sender, EventArgs e)
        {
            

        }

        private void dica_chk_CheckedChanged(object sender, EventArgs e)
        {
            if (dica_chk.Checked)
            {
                dica_lbl.Text = lista1.Atual.Info.TxtDica;

                //inicio do cronometro

                tempo_lbl.Text = tempoRestante.ToString() + "s";
                tmrTempo.Interval = 1000;
                tmrTempo.Start();
            }
            else {
                tmrTempo.Stop();
            }

        }

        private void dica_lbl_Click(object sender, EventArgs e)
        {

        }

        private void pontos_lbl_Click(object sender, EventArgs e)
        {

        }

        private void tmrTempo_Tick(object sender, EventArgs e)
        {
            tempoRestante--; // Para o tempo ir diminuindo a cada segundo
            tempo_lbl.Text = tempoRestante.ToString() + "s";

            if (tempoRestante == 0) // Tempo esgotado
            {
                tmrTempo.Stop();
                tempo_lbl.Text = "Tempo esgotado!";
                Ganhou();
            }
            
        }
    }
}
