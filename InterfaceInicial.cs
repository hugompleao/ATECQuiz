using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace ATECQuiz
{
    public partial class InterfaceInicial : Form
    {
        List<Jogador> ranking = new List<Jogador>(); //Lista de jogadores para aparecer no ranking
        string nomeJogador = ""; //Guarda nome jogador
        string temaEscolhido = ""; //Guarda tema escolhido

        public InterfaceInicial()
        {
            InitializeComponent();

            //Para Intruções e Ranking
            lbApoio.Hide();
            btnOK.Hide();

            //Para controlar o inicio do quiz 
            lblTema.Enabled = false;
            cbTema.Enabled = false;
            iniciarStripMenu.Enabled = false;
        }


        private void tbNome_TextChanged(object sender, EventArgs e) //controlar 1
        {
            if (string.IsNullOrEmpty(tbNome.Text))
            {
                MessageBox.Show("Deverá inserir o seu nome");
                return;
            }
            lblTema.Enabled = true;
            cbTema.Enabled = true;
        }


        private void cbTema_SelectedIndexChanged(object sender, EventArgs e) //controlar 2
        {
            if (string.IsNullOrEmpty(cbTema.Text))
            {
                return;
            }
            iniciarStripMenu.Enabled = true;
        }


        private void iniciarToolStrip_Click(object sender, EventArgs e)
        {
            nomeJogador = tbNome.Text;
            temaEscolhido = cbTema.SelectedItem.ToString();

            InterfacePerguntas quiz = new InterfacePerguntas(nomeJogador, temaEscolhido);
            quiz.Show();
            this.Hide();
        }


        private void rankingToolStrip_Click(object sender, EventArgs e)
        {
            MostrarRanking();//carregar dados
            AtivarLbApoio();

            ranking.Sort((x, y) => y.Pontuacao.CompareTo(x.Pontuacao)); //ordena por ordem decrescente

            lbApoio.Items.Add("Ranking Top 25:");
            for (int i = 0; i < Math.Min(25, ranking.Count); i++) //apresenta somente 25
            {
                lbApoio.Items.Add($"{i + 1}. {ranking[i].Nome} - {ranking[i].Pontuacao} pontos\n"); //apresenta Posição.Nome-Pontuação
            }

            if (ranking.Count == 0)
            {
                MessageBox.Show("O ranking não contém registos");
            }
        }
        void MostrarRanking()
        {
            //Busca a globalUtils com o caminho
            string caminho = GlobalUtils.CaminhoRankings;
            GlobalUtils.VerificarExistenciaCaminhos();

            string[] linhas = File.ReadAllLines(caminho);

            foreach (string linha in linhas)
            {
                string[] dados = linha.Split('|'); 

                if (dados.Length == 2) //verificar se contêm Nome e Pontuação
                {
                    ranking.Add(new Jogador { Nome = dados[0], Pontuacao = int.Parse(dados[1]) }); //apresentação
                }
            }
        }


        private void instrucoesToolStrip_Click(object sender, EventArgs e) //apresenta intruções
        {
            AtivarLbApoio();

            lbApoio.Items.Add("Instruções do Jogo:\n");
            lbApoio.Items.Add("1. Insira seu nome e de seguida escolha entre um dos vários temas");
            lbApoio.Items.Add("2. Responda a 5 perguntas por nível.");
            lbApoio.Items.Add("3. Existem 3 níveis no total por cada tema.");
            lbApoio.Items.Add("4. Caso responda corretamente a pelo menos 4 perguntas, avança para o próximo nível.");
            lbApoio.Items.Add("5. Chegará ao final do quiz o jogador que avançar nos 3 níveis de um tema.\n\n");
            lbApoio.Items.Add("Nota: Tema 'Aleatório': Questões aleatórias acerca dos temas");
        }
        private void btnOK_Click(object sender, EventArgs e) //Volta ao "normal"
        {
            DesativarLbApoio();
        }


        void AtivarLbApoio() //Mostrar lbApoio
        {
            lbApoio.Show();
            btnOK.Show();
            lblNome.Hide();
            tbNome.Hide();
            lblTema.Hide();
            cbTema.Hide();
            iniciarStripMenu.Enabled = false;
            instrucoesStripMenu.Enabled = false;
            rankingStripMenu.Enabled = false;
            sairStripMenu.Enabled = false;
        }
        void DesativarLbApoio() //Desativar lbApoio
        {
            lbApoio.Items.Clear();
            lbApoio.Hide();
            btnOK.Hide();
            lblNome.Show();
            tbNome.Show();
            lblTema.Show();
            cbTema.Show();
            iniciarStripMenu.Enabled = true;
            instrucoesStripMenu.Enabled = true;
            rankingStripMenu.Enabled = true;
            sairStripMenu.Enabled = true;
        }


        //Sair do quiz
        private void sairToolStrip_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("Tem certeza que deseja sair?", "Confirmar Saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
