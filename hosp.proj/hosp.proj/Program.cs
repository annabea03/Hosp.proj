using System;

namespace hosp.proj
{
    public class  Paciente
    {
        public string Nome;
        public int TipoPaciente;
    }

    class Program
    {
        static Paciente[] fila = new Paciente[15];
        static int numeroDePacientes = 0;

        static void Main(string[] args)
        {
            string opcao;

            do
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    Sistema de Controle de Fila Hospitalar   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1 - Cadastrar novo paciente");
                Console.WriteLine("2 - Listar pacientes na fila");
                Console.WriteLine("3 - Atender proximo paciente");
                Console.WriteLine("4 - Alterar dados de um paciente");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("q - Sair do programa");
                Console.WriteLine("========================================");
                Console.Write("Digite a opcao desejada: ");

                opcao = Console.ReadLine().ToLower();

                if (opcao == "1")
                {
                    CadastrarPaciente();
                }
                else if (opcao == "2")
                {
                    ListarPacientes();
                }
                else if (opcao == "3")
                {
                    AtenderPaciente();
                }
                else if (opcao == "4")
                {
                    AlterarPaciente();
                }
                else if (opcao == "q")
                {
                    Console.WriteLine("\nSaindo do sistema. Obrigado!");
                }
                else
                {
                    Console.WriteLine("\nOpção inválida!");
                }

                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();

            } while (opcao != "q");
        }

        static void CadastrarPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- Cadastro de Novo Paciente ---");

            if (numeroDePacientes >= 15)
            {
                Console.WriteLine("A fila está cheia! Não é possível cadastrar mais pacientes.");
                return;
            }

            Paciente novoPaciente = new Paciente();

            Console.Write("Digite o nome do paciente: ");
            novoPaciente.Nome = Console.ReadLine();

            Console.Write("O paciente é preferencial? (s/n): ");
            string pref = Console.ReadLine().ToLower();

            novoPaciente.TipoPaciente = 0;
            if (pref == "s")
            {
                novoPaciente.TipoPaciente = 1;
            }

            if (novoPaciente.TipoPaciente == 1)
            {
                int pontoDeInsercao = 0;
                while (pontoDeInsercao < numeroDePacientes && fila[pontoDeInsercao].TipoPaciente == 1)
                {
                    pontoDeInsercao = pontoDeInsercao + 1;
                }

                int i = numeroDePacientes;
                while (i > pontoDeInsercao)
                {
                    fila[i] = fila[i - 1];
                    i = i - 1;
                }

                fila[pontoDeInsercao] = novoPaciente;
            }
            else
            {
                fila[numeroDePacientes] = novoPaciente;
            }

            numeroDePacientes = numeroDePacientes + 1;
            Console.WriteLine("\nPaciente cadastrado com sucesso!");
        }

        static void ListarPacientes()
        {
            Console.Clear();
            Console.WriteLine("--- Pacientes na Fila ---");

            if (numeroDePacientes == 0)
            {
                Console.WriteLine("A fila está vazia.");
            }
            else
            {
                int i = 0;
                while (i < numeroDePacientes)
                {
                    string status = "[NÃO PREFERENCIAL]";
                    if (fila[i].TipoPaciente == 1)
                    {
                        status = "[PREFERENCIAL]";
                    }

                    Console.WriteLine((i + 1) + ". " + fila[i].Nome + " - " + status);
                    i = i + 1;
                }
            }
        }

        static void AtenderPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- Atendimento de Paciente ---");

            if (numeroDePacientes == 0)
            {
                Console.WriteLine("Nao ha pacientes para atender.");
            }
            else
            {
                Console.WriteLine("Atendendo paciente: " + fila[0].Nome);

                int i = 0;
                while (i < numeroDePacientes - 1)
                {
                    fila[i] = fila[i + 1];
                    i = i + 1;
                }

                numeroDePacientes = numeroDePacientes - 1;
                Console.WriteLine("\nPaciente atendido com sucesso!");
            }
        }

        static void AlterarPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- Alterar Dados Cadastrais ---");

            if (numeroDePacientes == 0)
            {
                Console.WriteLine("A fila está vazia. Nao ha dados para alterar.");
                return;
            }

            ListarPacientes();
            Console.WriteLine("-----------------------------------");
            Console.Write("\nDigite o número do paciente que deseja alterar: ");

            string entrada = Console.ReadLine();

            int i = 0;
            while (i < entrada.Length)
            {
                if (entrada[i] < '0' || entrada[i] > '9')
                {
                    Console.WriteLine("\nEntrada inválida! Digite apenas números.");
                    return;
                }
                i = i + 1;
            }

            if (entrada == "")
            {
                Console.WriteLine("\nEntrada vazia! Digite um número.");
                return;
            }

            int numeroEscolhido = int.Parse(entrada);

            if (numeroEscolhido < 1 || numeroEscolhido > numeroDePacientes)
            {
                Console.WriteLine("\nNúmero fora do intervalo válido!");
                return;
            }

            int indice = numeroEscolhido - 1;
            Paciente pacienteParaAlterar = fila[indice];

            Console.Write("Digite o novo nome para '" + pacienteParaAlterar.Nome + "': ");
            string novoNome = Console.ReadLine();

            Console.Write("O paciente é preferencial? (s/n): ");
            string pref = Console.ReadLine().ToLower();

            int novoStatus = 0;
            if (pref == "s")
            {
                novoStatus = 1;
            }

            i = indice;
            while (i < numeroDePacientes - 1)
            {
                fila[i] = fila[i + 1];
                i = i + 1;
            }
            numeroDePacientes = numeroDePacientes - 1;

            pacienteParaAlterar.Nome = novoNome;
            pacienteParaAlterar.TipoPaciente = novoStatus;

            if (pacienteParaAlterar.TipoPaciente == 1)
            {
                int pontoDeInsercao = 0;
                while (pontoDeInsercao < numeroDePacientes && fila[pontoDeInsercao].TipoPaciente == 1)
                {
                    pontoDeInsercao = pontoDeInsercao + 1;
                }

                i = numeroDePacientes;
                while (i > pontoDeInsercao)
                {
                    fila[i] = fila[i - 1];
                    i = i - 1;
                }

                fila[pontoDeInsercao] = pacienteParaAlterar;
            }
            else
            {
                fila[numeroDePacientes] = pacienteParaAlterar;
            }

            numeroDePacientes = numeroDePacientes + 1;
            Console.WriteLine("\nDados alterados e fila reorganizada com sucesso!");
        }
    }
}
