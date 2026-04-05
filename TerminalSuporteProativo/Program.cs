/*
 Heurísticas aplicadas neste código:

 #5 - Prevenção de Erros:
 Antes de executar ações críticas, como "Reiniciar Servidor" e
 "Formatar Unidade", o sistema pede confirmação extra ao usuário.

 #6 - Reconhecimento em vez de Recordação:
 O sistema exibe um menu fixo de comandos rápidos na tela, para que
 o usuário não precise decorar os comandos.

 #10 - Ajuda e Documentação:
 O comando "help" ou "?" mostra a explicação de cada função disponível
 sem encerrar o sistema.
*/

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.Title = "Terminal de Suporte Proativo";
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool executando = true;

        while (executando)
        {
            ExibirTelaPrincipal();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nDigite um comando: ");
            Console.ResetColor();
            string comando = Console.ReadLine()?.Trim().ToLower() ?? "";

            switch (comando)
            {
                case "1":
                case "ping":
                    ExecutarPing();
                    break;

                case "2":
                case "reiniciar":
                    ReiniciarServidor();
                    break;

                case "3":
                case "formatar":
                    FormatarUnidade();
                    break;

                case "help":
                case "?":
                    ExibirAjuda();
                    break;

                case "0":
                case "sair":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nEncerrando o sistema...");
                    Console.ResetColor();
                    executando = false;
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nComando não reconhecido.");
                    Console.WriteLine("Use o menu na tela ou digite 'help' para ver as opções disponíveis.");
                    Console.ResetColor();
                    Pausar();
                    break;
            }
        }
    }

    static void ExibirTelaPrincipal()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("===============================================");
        Console.WriteLine("      TERMINAL DE SUPORTE PROATIVO");
        Console.WriteLine("===============================================");
        Console.ResetColor();

        Console.WriteLine("Escolha uma das opções abaixo:\n");
        Console.WriteLine("[1] Pingar IP");
        Console.WriteLine("[2] Reiniciar Servidor");
        Console.WriteLine("[3] Formatar Unidade");
        Console.WriteLine("[0] Sair");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n-----------------------------------------------");
        Console.WriteLine("Comandos rápidos: ping | reiniciar | formatar | help | ? | sair");
        Console.WriteLine("-----------------------------------------------");
        Console.ResetColor();
    }

    static void ExibirAjuda()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("\n=== AJUDA DO SISTEMA ===");
        Console.ResetColor();

        Console.WriteLine("ping       ou [1] -> Testa um endereço IP informado pelo usuário.");
        Console.WriteLine("reiniciar  ou [2] -> Simula o reinício do servidor com confirmação.");
        Console.WriteLine("formatar   ou [3] -> Simula a formatação de uma unidade com alerta.");
        Console.WriteLine("help ou ?         -> Mostra esta documentação sem sair do sistema.");
        Console.WriteLine("sair       ou [0] -> Fecha o programa.");

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("\nDica: para IPs, use o formato xxx.xxx.xxx.xxx");
        Console.ResetColor();

        Pausar();
    }

    static void ExecutarPing()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=== TESTE DE PING ===");
        Console.ResetColor();

        Console.Write("\nDigite o endereço IP que deseja testar: ");
        string ip = Console.ReadLine()?.Trim() ?? "";

        if (EhIpValido(ip))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nSucesso: o IP {ip} foi reconhecido como válido.");
            Console.WriteLine("Simulando envio de pacotes...");
            Console.WriteLine("Resposta recebida com sucesso.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nAtenção: o valor informado não parece ser um IP válido.");
            Console.WriteLine("Formato esperado: xxx.xxx.xxx.xxx");
            Console.WriteLine("Exemplo: 192.168.0.1");
            Console.ResetColor();
        }

        Pausar();
    }

    static bool EhIpValido(string ip)
    {
        string padrao = @"^(\d{1,3}\.){3}\d{1,3}$";

        if (!Regex.IsMatch(ip, padrao))
            return false;

        string[] partes = ip.Split('.');

        foreach (string parte in partes)
        {
            if (!int.TryParse(parte, out int numero))
                return false;

            if (numero < 0 || numero > 255)
                return false;
        }

        return true;
    }

    static void ReiniciarServidor()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== REINICIAR SERVIDOR ===");
        Console.WriteLine("Esta ação pode interromper serviços temporariamente.");
        Console.ResetColor();

        Console.Write("\nDeseja realmente reiniciar o servidor? (s/n): ");
        string resposta = Console.ReadLine()?.Trim().ToLower() ?? "";

        if (resposta == "s")
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nConfirmação recebida.");
            Console.WriteLine("Servidor sendo reiniciado com segurança...");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nOperação cancelada pelo usuário.");
            Console.ResetColor();
        }

        Pausar();
    }

    static void FormatarUnidade()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("=== ALERTA CRÍTICO: FORMATAR UNIDADE ===");
        Console.WriteLine("Esta ação é perigosa e pode apagar todos os dados da unidade.");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("\nDigite CONFIRMAR para continuar ou qualquer outra coisa para cancelar: ");
        Console.ResetColor();
        string confirmacao = Console.ReadLine()?.Trim() ?? "";

        if (confirmacao.Equals("CONFIRMAR", StringComparison.OrdinalIgnoreCase))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nConfirmação aceita.");
            Console.WriteLine("Formatação simulada em andamento...");
            Console.WriteLine("Ação crítica executada com sucesso.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nA operação foi cancelada com segurança.");
            Console.ResetColor();
        }

        Pausar();
    }

    static void Pausar()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ResetColor();
        Console.ReadLine();
    }
}