using System;
using System.Threading;
using System.Threading.Tasks;

namespace sa03_brick_race
{
    internal class Jogo
    {
        private string posicaoCarro = "esquerda";
        private int pontos = 0;
        private int nivel = 1;
        private int vidas = 3;
        private double velocidade = 45;

        // Larguras internas fixas — toda a moldura é derivada destes dois números
        private const int LARGURA_PISTA = 27;
        private const int LARGURA_PAINEL = 32;

        public void Iniciar()
        {
            bool jogoAtivo = true;

            while (jogoAtivo)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo tecla = Console.ReadKey(true);

                    if (tecla.Key == ConsoleKey.LeftArrow || tecla.Key == ConsoleKey.A)
                        posicaoCarro = "esquerda";
                    else if (tecla.Key == ConsoleKey.RightArrow || tecla.Key == ConsoleKey.D)
                        posicaoCarro = "direita";
                    else if (tecla.Key == ConsoleKey.Escape)
                        jogoAtivo = false;
                }

                ExibirTela();
                Task.Delay(TimeSpan.FromMilliseconds(velocidade)).Wait();
            }
        }

        private string BordaTopo()
        {
            return "╔" + new string('═', LARGURA_PISTA + LARGURA_PAINEL + 1) + "╗";
        }

        private string BordaMeio()
        {
            return "╠" + new string('═', LARGURA_PISTA) + "╦" + new string('═', LARGURA_PAINEL) + "╣";
        }

        private string BordaBase()
        {
            return "╚" + new string('═', LARGURA_PISTA) + "╩" + new string('═', LARGURA_PAINEL) + "╝";
        }

        private string LinhaTitulo(string titulo)
        {
            int largura = LARGURA_PISTA + LARGURA_PAINEL + 1;
            int espacosEsquerda = (largura - titulo.Length) / 2;
            string conteudo = new string(' ', espacosEsquerda) + titulo;
            conteudo = conteudo.PadRight(largura);
            return "║" + conteudo + "║";
        }

        private string Linha(string pista, string painel)
        {
            string colPista = pista.PadRight(LARGURA_PISTA);
            string colPainel = painel.PadRight(LARGURA_PAINEL);
            return "║" + colPista + "║" + colPainel + "║";
        }

        private void ExibirTela()
        {
            Console.Clear();

            string carroTopo  = "  █";
            string carroCorpo = " ███";
            string carroMeio  = "  █";
            string carroBase  = " █ █";

            string esqTopo  = posicaoCarro == "esquerda" ? carroTopo  : "";
            string esqCorpo = posicaoCarro == "esquerda" ? carroCorpo : "";
            string esqMeio  = posicaoCarro == "esquerda" ? carroMeio  : "";
            string esqBase  = posicaoCarro == "esquerda" ? carroBase  : "";

            string dirTopo  = posicaoCarro == "direita" ? carroTopo  : "";
            string dirCorpo = posicaoCarro == "direita" ? carroCorpo : "";
            string dirMeio  = posicaoCarro == "direita" ? carroMeio  : "";
            string dirBase  = posicaoCarro == "direita" ? carroBase  : "";

            string faixaTopo  = "  │" + esqTopo.PadRight(8)  + "│" + dirTopo.PadRight(8)  + "│";
            string faixaCorpo = "  │" + esqCorpo.PadRight(8) + "│" + dirCorpo.PadRight(8) + "│";
            string faixaMeio  = "  │" + esqMeio.PadRight(8)  + "│" + dirMeio.PadRight(8)  + "│";
            string faixaBase  = "  │" + esqBase.PadRight(8)  + "│" + dirBase.PadRight(8)  + "│";

            Console.WriteLine(BordaTopo());
            Console.WriteLine(LinhaTitulo("BRICK RACE"));
            Console.WriteLine(BordaMeio());
            Console.WriteLine(Linha("  PISTA", "  PAINEL"));
            Console.WriteLine(Linha("  ┌────────┬────────┐", "  PONTOS  : " + pontos.ToString("D6")));
            Console.WriteLine(Linha("  │        │        │", "  NIVEL   : " + nivel.ToString("D2")));
            Console.WriteLine(Linha("  │        │        │", "  VIDAS   : " + vidas));
            Console.WriteLine(Linha("  │        │        │", "  VELOC.  : " + velocidade + " ms"));
            Console.WriteLine(Linha("  │        │        │", ""));
            Console.WriteLine(Linha("  │        │        │", "  CONTROLES"));         
            Console.WriteLine(Linha("  │        │        │", "  LEGENDA"));
            Console.WriteLine(Linha("  │        │        │", "  CARRO = jogador"));     
            Console.WriteLine(Linha("  │        │        │", "  OBSTACULO = bloqueio"));
             Console.WriteLine(Linha(faixaTopo,  "  A ou seta esquerda"));
            Console.WriteLine(Linha(faixaCorpo, "  D ou seta direita"));
            Console.WriteLine(Linha(faixaMeio,  "  ESC = sair"));
            Console.WriteLine(Linha(faixaBase,  ""));
            Console.WriteLine(Linha("  └────────┴────────┘", ""));
            Console.WriteLine(BordaBase());
        }
    }
}