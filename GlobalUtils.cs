using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATECQuiz
{
    internal class GlobalUtils
    {
        //declaração das variaveis imutaveis - caminho dos .txt 
        public static readonly string CaminhoPerguntas = @"C:/ATECQuiz/Perguntas.txt";

        public static readonly string CaminhoRankings = @"C:/ATECQuiz/Ranking.txt";

        public static readonly string CaminhoImagens = @"C:/ATECQuiz/Imagens/";

        //Verificar a existencia de caminhos
        public static void VerificarExistenciaCaminhos()
        {
            if (!File.Exists(CaminhoPerguntas))
            {
                MessageBox.Show($"Arquivo não encontrado {CaminhoPerguntas} !", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!File.Exists(CaminhoRankings))
            {
                MessageBox.Show($"Arquivo não encontrado {CaminhoRankings} !", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!Directory.Exists(CaminhoImagens))
            {
                MessageBox.Show($"Arquivo não encontrado {CaminhoImagens} !", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
