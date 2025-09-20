using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ATECQuiz
{
    public partial class InterfacePerguntas : Form
    {
        string nomeJogador;
        string tema;
        int pontuacao = 0;
        int perguntasRespondidas = 0;
        int respostasCorretas = 0;
        int nivelAtual = 1;

        List<Pergunta> perguntas = new List<Pergunta>(); //todas as perguntas carregadas
        List<Pergunta> perguntasAtuais = new List<Pergunta>(); //perguntas de acordo com nivel e tema

        Pergunta perguntaAtual;

        Random random = new Random();

        public InterfacePerguntas(string nome, string temaEscolhido)
        {  
            InitializeComponent();

            nomeJogador = nome;
            tema = temaEscolhido;
            lblTemaEscolhido.Text = ($"Tema: {temaEscolhido}");

            MostrarPerguntas(); //Carrega perguntas do arquivo
            MostrarImagens(); //Mostra imagem do tema
            CarregarPerguntasNivelTema(); //Filtra perguntas por nível e tema
            MostrarPerguntaAleatoria();  //Mostra as perguntas de forma aleatoria
        }


        void MostrarImagens()
        {
            //Busca a globalUtils com o caminho e de seguida a imagem de acordo com o tema
            string caminho = GlobalUtils.CaminhoImagens;
            GlobalUtils.VerificarExistenciaCaminhos();

            switch (tema)
            {
                case "Desporto":
                    pictureBox.Image = Image.FromFile(Path.Combine(caminho, "Desporto.png"));
                    break;

                case "História":
                    pictureBox.Image = Image.FromFile(Path.Combine(caminho, "História.png"));
                    break;

                case "Cinema":
                    pictureBox.Image = Image.FromFile(Path.Combine(caminho, "Cinema.png"));
                    break;

                case "Aleatório":
                    pictureBox.Image = Image.FromFile(Path.Combine(caminho, "Aleatório.png"));
                    break;
            }
        }


        void MostrarPerguntas()
        {
            string caminho = GlobalUtils.CaminhoPerguntas;
            GlobalUtils.VerificarExistenciaCaminhos();
            
            string[] linhas = File.ReadAllLines(caminho); //Lê linhas do arquivo
            string temaAtual = "";
            int nivelLido = 0; 

            foreach (string linha in linhas)
            {
                if (linha.Contains("-")) //Encontra tema
                {
                    temaAtual = linha.Substring(1);
                }
                else if (linha.Contains("Nivel ")) //Encontra nivel
                {
                    nivelLido = int.Parse(linha.Split(' ')[1]);
                }
                else if (linha.Contains('|')) //Encontra pergunta
                {
                    string[] partesDaPergunta = linha.Split('|');

                    if (partesDaPergunta.Length >= 3) // Garante que tem: pergunta, opções, resposta
                    {
                        Pergunta p = new Pergunta(); //Cria nova pergunta
                        p.Tema = temaAtual;
                        p.Nivel = nivelLido;
                        p.Frase = partesDaPergunta[0].Trim();

                        //pega as opções de resposta de uma pergunta(que estão todas juntas em uma única linha do arquivo, separadas por vírgula)
                        //e transformá-as em um array de opções individuais separadas por virgula
                        p.Opcoes = partesDaPergunta[1].Split(',').Select(op => op.Trim()).ToArray();

                        // Permite me encontrar a resposta correta
                        p.OpcaoCorreta = Array.IndexOf(p.Opcoes, partesDaPergunta[2].Trim());

                        // Só adiciona se a resposta correta existir nas opções
                        if (p.OpcaoCorreta >= 0)
                        {
                            perguntas.Add(p);
                        }
                    }
                }
            }
        }


        void CarregarPerguntasNivelTema()
        {
            if (tema != "Aleatório")
            {
                // Verifica se há perguntas para o tema e nível atual
                perguntasAtuais = perguntas.Where(p => p.Nivel == nivelAtual && p.Tema == tema).ToList();
            }
            else if (tema == "Aleatório")
            {
                //Para perguntas tema Aleatório e nivel atual
                perguntasAtuais = perguntas.Where(p => p.Nivel == nivelAtual).ToList();
            }
            else if (perguntasAtuais.Count == 0)
            {
                //Trata erro 
                MessageBox.Show($"Nenhuma pergunta encontrada", "Erro", MessageBoxButtons.OK ,MessageBoxIcon.Error);
                this.Close();
            }
        }


        void MostrarPerguntaAleatoria()
        {
            //perguntas aleatorias de acordo com o indice das perguntas 
            int indice = random.Next(perguntasAtuais.Count);
            perguntaAtual = perguntasAtuais[indice];
            perguntasAtuais.RemoveAt(indice);

            //add as respetivos lugares
            lblPergunta.Text = perguntaAtual.Frase;

            btnOpcao1.Text = perguntaAtual.Opcoes[0];
            btnOpcao2.Text = perguntaAtual.Opcoes[1];
            btnOpcao3.Text = perguntaAtual.Opcoes[2];
            btnOpcao4.Text = perguntaAtual.Opcoes[3];
        }


        void VerificarResposta(int opcao)
        {
            if (opcao == perguntaAtual.OpcaoCorreta)
            {
                lblCertoErrado.Visible = true; //torna lbl visivel para o timer
                lblCertoErrado.Text = "✅";

                timerRespostaCertaErrada.Interval = 750;
                timerRespostaCertaErrada.Start();

                pontuacao += 10;
                respostasCorretas++;
            }
            else
            {
                lblCertoErrado.Visible = true;
                lblCertoErrado.Text = "❎";

                timerRespostaCertaErrada.Interval = 750;
                timerRespostaCertaErrada.Start();
            }
            perguntasRespondidas++;

            //Verificação para passar ao prox. nivel
            if (perguntasRespondidas == 5)
            {
                if (respostasCorretas >= 4 && nivelAtual < 3)
                {
                    MessageBox.Show($"Avançou para o próximo nível", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    nivelAtual++;
                    perguntasRespondidas = 0;
                    respostasCorretas = 0;
                    CarregarPerguntasNivelTema();
                }
                else if (respostasCorretas < 4 || nivelAtual == 3 || perguntasAtuais.Count == 5)
                {
                    FimDoJogo();
                    return;
                }
            }
            MostrarPerguntaAleatoria();
        }

        private void timerRespostaCertaErrada_Tick(object sender, EventArgs e)
        {
            lblCertoErrado.Visible = false;
            timerRespostaCertaErrada.Stop();
        }


        //Verifica a resposta apartir dos indices
        private void btnOpcao1_Click(object sender, EventArgs e)
        {
            VerificarResposta(0);
        }
        private void btnOpcao2_Click(object sender, EventArgs e)
        {
            VerificarResposta(1);
        }
        private void btnOpcao3_Click(object sender, EventArgs e)
        {
            VerificarResposta(2);
        }
        private void btnOpcao4_Click(object sender, EventArgs e)
        {
            VerificarResposta(3);
        }

        //acrescenta ao ficheiro ranking 
        void RegistarRanking(string nome, int pontuacao)
        {
            string caminho = GlobalUtils.CaminhoRankings;

            StreamWriter escreverFicheiro = File.AppendText(caminho);
            {
                escreverFicheiro.WriteLine($"{nome}|{pontuacao}");
            }
            escreverFicheiro.Close();
        }


        //Fim do jogo
        void FimDoJogo()
        {
            PontuacaoFinal = pontuacao;
            MessageBox.Show($"Fim do ATECQuiz!\n\nPontuação final: {PontuacaoFinal}");

            Jogador j = new Jogador { Nome = nomeJogador, Pontuacao = PontuacaoFinal };
            RegistarRanking(nomeJogador, PontuacaoFinal);

            DialogResult resultado = MessageBox.Show("Deseja jogar novamente ?", "ATECQuiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                InterfaceInicial menuInicial = new InterfaceInicial();
                menuInicial.Show();
                this.Close();
            }
            else
            {
                Application.Exit();
            }
        }


        //volta à Int.I com penalização
        private void voltarMenuInicialStripMenu_Click(object sender, EventArgs e) //para caso queira ver o ranking nao tenho que sair do programa 
        {
            DialogResult resultado = MessageBox.Show("Deseja desistir do quiz ?\n(Ira ser penalizado no ranking com 0 pontos)", "Confirmar Desistência", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                RegistarRanking(nomeJogador, PontuacaoFinal);
                InterfaceInicial menuInicial = new InterfaceInicial();
                menuInicial.Show();
                this.Close();
            }
        }


        //estrutura das classes
        public class Pergunta
        {
            public string Tema { get; set; }
            public int Nivel { get; set; }
            public string Frase { get; set; }
            public string[] Opcoes { get; set; }
            public int OpcaoCorreta { get; set; }
        }

        public int PontuacaoFinal { get; set; }
    }
    //fora da classe para conseguir ter acesso na classe Int.I do proj.
    public class Jogador
    {
        public string Nome { get; set; }
        public int Pontuacao { get; set; }
    }
}