// Adicionando o código modificado para Form1.cs


using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq; // Necessário para o método All()
using System.Windows.Forms;
using System.Globalization; // Para remover acentos
using System.Text; // Para remover acentos

namespace apListaLigada
{
    public partial class FrmForca : Form
    {
        ListaDupla<Palavra> lista1;

        // Variáveis de estado do jogo
        private Palavra palavraSorteada;
        private string palavraAtualJogo; // Palavra sorteada, sem acentos e em maiúsculas
        private bool[] letrasAcertadas;
        private int erros;
        private int pontuacao;
        private int tempoRestante; // Em segundos
        private const int TEMPO_MAXIMO = 60; // Tempo máximo em segundos com dica (ajuste conforme necessário)
        private const int MAX_ERROS = 8; // Número máximo de erros permitidos

        // Controles da interface gráfica relacionados à forca (nomes verificados/ajustados do Designer)
        private PictureBox[] partesForca;
        private PictureBox pbJogadorAnimacao; // PictureBox para animação de derrota

        public FrmForca()
        {
            InitializeComponent();
            InicializarComponentesJogo();
        }

        // Método para inicializar componentes específicos do jogo
        private void InicializarComponentesJogo()
        {
            // Inicializar o array de partes da forca (AJUSTE OS NOMES CONFORME SEU FORMULÁRIO)
            // A ordem importa para a sequência de erros
            partesForca = new PictureBox[] {
                pbCabeca, pbCorpo, pbBracoEsq, pbBracoDir, pbPernaEsq, pbPernaDir, pbMaoEsq, pbMaoDir
            };

            // Esconder todas as partes da forca inicialmente
            foreach (var parte in partesForca)
            {
                if (parte != null) // Verificar se o controle existe no Designer
                    parte.Visible = false;
            }

            // Associar o mesmo handler de evento para todos os botões de letra
            // Assumindo que os botões estão em um Panel chamado 'pnBotoes'
            if (pnBotoes != null)
            {
                foreach (Control ctl in pnBotoes.Controls)
                {
                    if (ctl is Button btnLetra)
                    {
                        btnLetra.Click += Letra_Click; // Associa o evento
                    }
                }
            }
            else
            {
                // Se não houver painel, associar manualmente ou ajustar a lógica
                // Exemplo: btnA.Click += Letra_Click; btnB.Click += Letra_Click; ...
            }

            // Configurar timer de tempo (tmrTempo)
            if (tmrTempo != null)
            {
                tmrTempo.Interval = 1000; // 1 segundo
                tmrTempo.Tick += tmrTempo_Tick;
                tmrTempo.Enabled = false; // Começa desabilitado
            }

            // Configurar timer de animação (tmrAnimacao)
            pbJogadorAnimacao = pbJogador; // Associe ao PictureBox correto no seu Designer
            if (tmrAnimacao != null && pbJogadorAnimacao != null)
            {
                tmrAnimacao.Interval = 50; // Intervalo para animação (ajuste para velocidade desejada)
                tmrAnimacao.Tick += tmrAnimacao_Tick;
                tmrAnimacao.Enabled = false;
                pbJogadorAnimacao.Visible = false; // Começa invisível
                // Defina a imagem inicial se houver uma específica
                // pbJogadorAnimacao.Image = Properties.Resources.imagem_inicial_jogador;
            }

            // Configurações iniciais de labels
            if (lblPontos != null) lblPontos.Text = "Pontos: 0";
            if (lblTempo != null) lblTempo.Text = "Tempo: -";
            if (dica_lbl != null) dica_lbl.Text = "???";

            // Desabilitar botões de letras inicialmente
            HabilitarBotoesLetras(false);
        }

        // Função para remover acentos (útil para comparação)
        private string RemoverAcentos(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return texto;

            var normalizedString = texto.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        // Método para habilitar/desabilitar todos os botões de letras
        private void HabilitarBotoesLetras(bool habilitar)
        {
            if (pnBotoes != null)
            {
                foreach (Control ctl in pnBotoes.Controls)
                {
                    if (ctl is Button btnLetra)
                    {
                        btnLetra.Enabled = habilitar;
                    }
                }
            }
            // Adicione aqui se os botões não estiverem em um painel
        }

        // --- Lógica Principal do Jogo --- 

        private void iniciar_btn_Click(object sender, EventArgs e)
        {
            if (lista1 == null || lista1.EstaVazia)
            {
                MessageBox.Show("Por favor, carregue um arquivo de palavras antes de iniciar o jogo.", "Lista Vazia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Ocultar/Desabilitar abas de Cadastro e Listagem
            // Usar Enabled = false é geralmente melhor que remover/adicionar
            if (tpCadastro != null) tpCadastro.Enabled = false;
            if (tpListagem != null) tpListagem.Enabled = false;
            // Opcional: Mudar para a aba do jogo
            if (tabControl1 != null && tpForca != null) tabControl1.SelectedTab = tpForca;

            // 2. Sortear palavra da ListaDupla
            Random random = new Random();
            int indicePalavraRandom = random.Next(lista1.QuantosNos); // Sorteia índice de 0 a QuantosNos-1
            lista1.PosicionarEm(indicePalavraRandom); // Posiciona a lista no nó sorteado
            palavraSorteada = lista1.Atual.Info; // Pega a informação (Palavra) do nó atual

            // Preparar a palavra para o jogo (maiúsculas, sem espaços extras, sem acentos)
            palavraAtualJogo = RemoverAcentos(palavraSorteada.TxtPalavra.Trim()).ToUpper();

            // 3. Resetar estado do jogo
            erros = 0;
            pontuacao = 0;
            if (lblPontos != null) lblPontos.Text = "Pontos: 0";
            letrasAcertadas = new bool[palavraAtualJogo.Length];
            Array.Fill(letrasAcertadas, false); // Garante que todos são false

            // Esconder partes da forca
            foreach (var parte in partesForca)
            {
                if (parte != null) parte.Visible = false;
            }

            // Resetar e habilitar botões de letras
            HabilitarBotoesLetras(true);

            // Limpar label da dica
            if (dica_lbl != null) dica_lbl.Text = "???";

            // 4. Exibir dica (se selecionado) e iniciar/parar timer de tempo
            if (dica_chk != null && dica_chk.Checked)
            {
                if (dica_lbl != null) dica_lbl.Text = palavraSorteada.TxtDica;
                tempoRestante = TEMPO_MAXIMO;
                if (lblTempo != null) lblTempo.Text = $"Tempo: {tempoRestante}s";
                if (tmrTempo != null) tmrTempo.Start();
            }
            else
            {
                if (tmrTempo != null) tmrTempo.Stop();
                if (lblTempo != null) lblTempo.Text = "Tempo: -";
            }

            // 5. Configurar DataGridView para exibir a palavra
            if (dataGridView1 != null)
            {
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                dataGridView1.ColumnCount = palavraAtualJogo.Length;
                dataGridView1.RowCount = 1;
                dataGridView1.RowHeadersVisible = false; // Esconder cabeçalho da linha
                dataGridView1.ColumnHeadersVisible = false; // Esconder cabeçalho da coluna
                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.ReadOnly = true; // Impedir edição direta
                dataGridView1.ScrollBars = ScrollBars.None; // Sem barras de rolagem

                for (int i = 0; i < palavraAtualJogo.Length; i++)
                {
                    dataGridView1.Columns[i].Name = "col" + i;
                    dataGridView1.Columns[i].Width = 35; // Ajustar largura
                    dataGridView1.Rows[0].Cells[i].Value = "_"; // Caractere inicial
                }
                dataGridView1.ClearSelection(); // Remover seleção
                dataGridView1.Height = dataGridView1.Rows[0].Height + 2; // Ajustar altura
            }

            // 6. Habilitar/Desabilitar botões principais
            if (iniciar_btn != null) iniciar_btn.Enabled = false;
            // Botões de letras já habilitados acima

            // Parar animação de derrota se estiver ocorrendo
            if (tmrAnimacao != null) tmrAnimacao.Stop();
            if (pbJogadorAnimacao != null) pbJogadorAnimacao.Visible = false;
        }

        // Handler unificado para os botões de letra
        private void Letra_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(palavraAtualJogo)) return; // Jogo não iniciado ou finalizado

            Button botaoClicado = sender as Button;
            if (botaoClicado == null || !botaoClicado.Enabled) return; // Ignora se não for botão ou já clicado

            botaoClicado.Enabled = false; // Desabilitar botão após clique
            char letra = botaoClicado.Text.ToUpper()[0]; // Pegar a letra (já está em maiúscula nos botões)

            bool acertouLetra = false;
            for (int i = 0; i < palavraAtualJogo.Length; i++)
            {
                // Compara a letra clicada com a letra na palavra (já sem acentos e maiúscula)
                if (palavraAtualJogo[i] == letra)
                {
                    if (!letrasAcertadas[i]) // Só processa se ainda não foi acertada
                    {
                        if (dataGridView1 != null) dataGridView1.Rows[0].Cells[i].Value = letra.ToString();
                        letrasAcertadas[i] = true;
                        acertouLetra = true;
                    }
                }
            }

            if (acertouLetra)
            {
                pontuacao++; // Ganha 1 ponto por letra correta (primeira vez)
                // Verificar condição de vitória
                if (letrasAcertadas.All(acerto => acerto == true)) // Verifica se todas as posições são true
                {
                    pontuacao += 5; // Bônus por acertar a palavra
                    FimDeJogo(true); // Venceu
                }
            }
            else
            {
                pontuacao--; // Perde 1 ponto por erro
                erros++;
                // Mostrar parte da forca correspondente ao erro
                if (erros > 0 && erros <= MAX_ERROS)
                {
                    // A ordem no array partesForca deve corresponder à ordem de exibição dos erros
                    if (partesForca != null && erros - 1 < partesForca.Length && partesForca[erros - 1] != null)
                    {
                        partesForca[erros - 1].Visible = true;
                    }
                }

                // Verificar condição de derrota por erros
                if (erros >= MAX_ERROS)
                {
                    FimDeJogo(false); // Perdeu
                }
            }

            // Atualizar pontuação na tela
            if (lblPontos != null) lblPontos.Text = $"Pontos: {pontuacao}";
        }

        // Evento Tick do Timer de Tempo
        private void tmrTempo_Tick(object sender, EventArgs e)
        {
            if (tempoRestante > 0)
            {
                tempoRestante--;
                if (lblTempo != null) lblTempo.Text = $"Tempo: {tempoRestante}s";

                if (tempoRestante == 0)
                {
                    if (tmrTempo != null) tmrTempo.Stop(); // Para o timer
                    MessageBox.Show("O tempo acabou!", "Tempo Esgotado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    FimDeJogo(false); // Perdeu por tempo
                }
            }
        }

        // Método chamado ao final do jogo (vitória ou derrota)
        private void FimDeJogo(bool venceu)
        {
            if (tmrTempo != null) tmrTempo.Stop(); // Parar timer de tempo
            HabilitarBotoesLetras(false); // Desabilitar todos os botões de letras

            // Revelar a palavra completa no DataGridView se o jogador perdeu
            if (!venceu && dataGridView1 != null && !string.IsNullOrEmpty(palavraAtualJogo))
            {
                for (int i = 0; i < palavraAtualJogo.Length; i++)
                {
                    dataGridView1.Rows[0].Cells[i].Value = palavraAtualJogo[i].ToString();
                }
            }

            // Reabilitar abas e botão Iniciar
            if (tpCadastro != null) tpCadastro.Enabled = true;
            if (tpListagem != null) tpListagem.Enabled = true;
            if (iniciar_btn != null) iniciar_btn.Enabled = true;

            // Exibir mensagem de resultado
            string mensagemFinal;
            string tituloFinal;
            MessageBoxIcon iconeFinal;

            if (venceu)
            {
                mensagemFinal = $"Parabéns! Você acertou a palavra '{palavraSorteada.TxtPalavra}'!\n\nPontuação final: {pontuacao}";
                tituloFinal = "Vitória!";
                iconeFinal = MessageBoxIcon.Information;
            }
            else
            {
                mensagemFinal = $"Que pena! Você perdeu. A palavra era '{palavraSorteada.TxtPalavra}'.\n\nPontuação final: {pontuacao}";
                tituloFinal = "Derrota!";
                iconeFinal = MessageBoxIcon.Warning;
                // Iniciar animação de derrota
                IniciarAnimacaoDerrota();
            }

            MessageBox.Show(mensagemFinal, tituloFinal, MessageBoxButtons.OK, iconeFinal);

            // Limpa a palavra atual para indicar que o jogo acabou
            palavraAtualJogo = null;
        }

        // --- Lógica de Animação de Derrota --- 
        private int frameAnimacao = 0;
        private int posYInicialAnimacao;
        private const int TOTAL_FRAMES_ANIMACAO = 30; // Número de "passos" da animação
        private const int DESLOCAMENTO_ANIMACAO = 5; // Pixels a mover por frame

        private void IniciarAnimacaoDerrota()
        {
            if (tmrAnimacao == null || pbJogadorAnimacao == null) return; // Componentes não existem

            // Configurar estado inicial da animação
            // Assumindo que a imagem inicial já está carregada ou defina aqui
            // pbJogadorAnimacao.Image = Properties.Resources.jogador_subindo_frame1;
            pbJogadorAnimacao.Visible = true;
            posYInicialAnimacao = pbJogadorAnimacao.Top; // Guarda a posição inicial
            frameAnimacao = 0;
            tmrAnimacao.Start();
        }

        private void tmrAnimacao_Tick(object sender, EventArgs e)
        {
            if (frameAnimacao < TOTAL_FRAMES_ANIMACAO)
            {
                // Mover a imagem para cima
                pbJogadorAnimacao.Top -= DESLOCAMENTO_ANIMACAO;

                // Opcional: Trocar frame da imagem se for uma animação quadro a quadro
                // Ex: pbJogadorAnimacao.Image = ObterImagemFrame(frameAnimacao);

                frameAnimacao++;
            }
            else
            {
                // Fim da animação
                tmrAnimacao.Stop();
                pbJogadorAnimacao.Visible = false; // Esconder após animação
                pbJogadorAnimacao.Top = posYInicialAnimacao; // Resetar posição para a próxima vez
            }
        }


        // --- Métodos Existentes (CRUD da Lista e Navegação) --- 
        // MANTENHA OS MÉTODOS ABAIXO COMO ESTAVAM NO SEU CÓDIGO ORIGINAL
        // (FazerLeitura, btnIncluir, btnBuscar, btnExcluir, FrmAlunos_FormClosing, ExibirDados, etc.)

        private void FazerLeitura(ref ListaDupla<Palavra> qualLista)
        {
            qualLista = new ListaDupla<Palavra>();
            if (dlgAbrir.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamReader arquivo = new StreamReader(dlgAbrir.FileName))
                    {
                        string linha;
                        while ((linha = arquivo.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(linha) && linha.Length > Palavra.TamanhoDica) // Validação básica
                            {
                                Palavra palavraInserida = new Palavra(linha);
                                qualLista.InserirAposFim(palavraInserida);
                            }
                        }
                    }
                    MessageBox.Show("Arquivo lido com sucesso!");
                    lista1.PosicionarNoInicio();
                    ExibirRegistroAtual();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao ler o arquivo: {ex.Message}", "Erro de Leitura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    qualLista = new ListaDupla<Palavra>(); // Reseta a lista em caso de erro
                }
            }
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (lista1 == null) lista1 = new ListaDupla<Palavra>();

            if (!string.IsNullOrWhiteSpace(txtPalavra.Text) && !string.IsNullOrWhiteSpace(txtDica.Text))
            {
                var novaPalavra = new Palavra(txtPalavra.Text, txtDica.Text);
                if (!lista1.InserirEmOrdem(novaPalavra))
                    MessageBox.Show("Palavra já existe na lista.", "Inclusão Falhou", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("Palavra incluída em ordem.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ExibirRegistroAtual(); // Atualiza a exibição para o novo registro ou o atual
                    // Limpar campos após incluir?
                    // txtPalavra.Clear();
                    // txtDica.Clear();
                }
            }
            else
            {
                MessageBox.Show("Por favor, preencha a palavra e a dica.", "Campos Vazios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (lista1 == null || lista1.EstaVazia)
            {
                MessageBox.Show("A lista está vazia. Carregue um arquivo ou inclua palavras.", "Lista Vazia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtPalavra.Text))
            {
                var palavraProc = new Palavra(txtPalavra.Text, ""); // Dica não importa para busca
                if (!lista1.Existe(palavraProc)) // Existe posiciona no nó se encontrar
                    MessageBox.Show("Palavra não encontrada na lista!", "Busca", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    ExibirRegistroAtual(); // Exibe o nó encontrado
            }
            else
            {
                MessageBox.Show("Digite a palavra que deseja buscar.", "Busca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (lista1 == null || lista1.EstaVazia || lista1.Atual == null)
            {
                MessageBox.Show("Nenhuma palavra selecionada para excluir.", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Pega a palavra do nó atual (que está sendo exibida)
            Palavra palavraAtualExibida = lista1.Atual.Info;

            var result = MessageBox.Show(
                $"Tem certeza que deseja remover a palavra '{palavraAtualExibida.TxtPalavra}' e sua dica?",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (lista1.Remover(palavraAtualExibida)) // Tenta remover o nó atual
                {
                    MessageBox.Show("Palavra removida com sucesso.", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ExibirRegistroAtual(); // Exibe o próximo nó ou limpa se a lista ficou vazia
                }
                else
                {
                    // Isso não deveria acontecer se o nó atual é válido, mas por segurança:
                    MessageBox.Show("Erro ao tentar remover a palavra.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FrmAlunos_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (lista1 != null && !lista1.EstaVazia) // Só pergunta se houver dados
            {
                if (dlgSalvar.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        lista1.GravarDados(dlgSalvar.FileName);
                        MessageBox.Show("Dados salvos com sucesso!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao salvar os dados: {ex.Message}", "Erro de Gravação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Opcional: Cancelar o fechamento se houve erro?
                        // e.Cancel = true;
                    }
                }
            }
        }

        private void ExibirDados(ListaDupla<Palavra> aLista, ListBox lsb, Direcao qualDirecao)
        {
            if (lsb == null) return;
            lsb.Items.Clear();
            if (aLista != null && !aLista.EstaVazia)
            {
                var dadosDaLista = aLista.Listagem(qualDirecao);
                foreach (Palavra palavra in dadosDaLista)
                    lsb.Items.Add(palavra.ToString()); // Usar ToString() da classe Palavra
            }
        }

        private void tabControl1_Enter(object sender, EventArgs e)
        {
            // Ao entrar na aba de listagem, atualiza a exibição
            if (tabControl1.SelectedTab == tpListagem)
            {
                 if (rbFrente.Checked)
                    ExibirDados(lista1, lsbDados, Direcao.paraFrente);
                 else if (rbTras.Checked)
                    ExibirDados(lista1, lsbDados, Direcao.paraTras);
                 else
                    rbFrente.Checked = true; // Garante que uma opção esteja selecionada
            }
        }

        private void FrmAlunos_Load(object sender, EventArgs e)
        {
            // Tenta carregar um arquivo padrão ou pergunta ao usuário
            // FazerLeitura(ref lista1); // Ou carrega automaticamente se desejar
            // ExibirRegistroAtual();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (lista1 != null) lista1.PosicionarNoInicio();
            ExibirRegistroAtual();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (lista1 != null) lista1.Retroceder();
            ExibirRegistroAtual();
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            if (lista1 != null) lista1.Avancar();
            ExibirRegistroAtual();
        }

        private void btnFim_Click(object sender, EventArgs e)
        {
            if (lista1 != null) lista1.PosicionarNoFinal();
            ExibirRegistroAtual();
        }

        private void ExibirRegistroAtual()
        {
            if (lista1 != null && !lista1.EstaVazia && lista1.Atual != null)
            {
                var palavraAtual = lista1.Atual.Info;
                txtPalavra.Text = palavraAtual.TxtPalavra;
                txtDica.Text = palavraAtual.TxtDica;
                if (slRegistro != null) // Verifica se o StatusLabel existe
                   slRegistro.Text = $"Registro: {lista1.NumeroDoNoAtual + 1} / {lista1.QuantosNos}";
            }
            else
            {
                // Limpa os campos se a lista estiver vazia ou sem nó atual
                txtPalavra.Clear();
                txtDica.Clear();
                if (slRegistro != null)
                   slRegistro.Text = "Registro: 0 / 0";
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lista1 != null && !lista1.EstaVazia && lista1.Atual != null)
            {
                if (!string.IsNullOrWhiteSpace(txtDica.Text)) // Permite editar apenas a dica
                {
                    lista1.Atual.Info.TxtDica = txtDica.Text;
                    MessageBox.Show("Dica atualizada com sucesso.", "Edição", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // ExibirRegistroAtual(); // Já está exibindo o atual, não precisa recarregar
                }
                else
                {
                    MessageBox.Show("O campo da dica não pode ficar vazio.", "Edição Falhou", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    // Restaura a dica original
                    txtDica.Text = lista1.Atual.Info.TxtDica;
                }
            }
            else
            {
                MessageBox.Show("Nenhuma palavra selecionada para editar.", "Edição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close(); // Fecha o formulário (o evento FormClosing cuidará de salvar se necessário)
        }

        private void rbTras_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTras.Checked)
                ExibirDados(lista1, lsbDados, Direcao.paraTras);
        }

        private void rbFrente_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFrente.Checked)
                ExibirDados(lista1, lsbDados, Direcao.paraFrente);
        }

        // --- Eventos não utilizados ou que não precisam de código adicional --- 
        // Remova ou deixe vazios se não forem necessários.
        private void btnLerArquivo1_Click(object sender, EventArgs e) { /* Se houver um botão específico para ler o arquivo 1 */ }
        private void btnCancelar_Click(object sender, EventArgs e) { /* Se houver lógica de cancelamento em edição */ }
        private void tpForca_Click(object sender, EventArgs e) { }
        private void forca_Click(object sender, EventArgs e) { /* Provavelmente o painel ou grupo da forca */ }
        private void adivinhe_Click(object sender, EventArgs e) { /* Label? */ }
        private void label3_Click(object sender, EventArgs e) { /* Label? */ }
        private void nome_lbl_Click(object sender, EventArgs e) { /* Label? */ }
        private void dica_Click(object sender, EventArgs e) { /* Label 'Dica:'? */ }
        private void dica_chk_CheckedChanged(object sender, EventArgs e)
        {
            // Se o jogo estiver em andamento, mudar o estado da dica pode ter efeitos
            if (!string.IsNullOrEmpty(palavraAtualJogo)) // Verifica se o jogo está rodando
            {
                if (dica_chk.Checked)
                {
                    dica_lbl.Text = palavraSorteada.TxtDica;
                    // Reiniciar timer? Ou só continuar?
                    if (tempoRestante <= 0) tempoRestante = TEMPO_MAXIMO; // Reinicia se já tinha acabado
                    lblTempo.Text = $"Tempo: {tempoRestante}s";
                    if (tmrTempo != null) tmrTempo.Start();
                }
                else
                {
                    dica_lbl.Text = "???";
                    if (tmrTempo != null) tmrTempo.Stop();
                    lblTempo.Text = "Tempo: -";
                }
            }
        }
        private void dica_lbl_Click(object sender, EventArgs e) { /* Label onde a dica aparece */ }

        // Eventos de cliques nas partes da forca (geralmente não precisam de código)
        private void cabecaNaoMorta_Click(object sender, EventArgs e) { }
        private void corpo_Click(object sender, EventArgs e) { }
        private void maoDireita_Click(object sender, EventArgs e) { }
        private void peDireito_Click(object sender, EventArgs e) { }

    }
}

