using System;
using System.Collections.Generic;
using System.IO;

namespace IfcMerge
{
    public class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--version")
            {
                Console.WriteLine($"DLM.IFC.Merge {AsmblyVer}");
                return 1;
            }

            var erros = new List<string>();
            var ajuda = args.Length > 0 && (args[0] == "--help" || args[0] == "help");
            var opcoes = ajuda ? null : Options.Ler(args, erros);
            if (opcoes == null)
            {
                foreach (var erro in erros)
                {
                    Console.Error.WriteLine(erro);
                }
                Console.Error.WriteLine(Options.Ajuda);
                return 1;
            }

            Run(opcoes);
            return 0;
        }

        static string AsmblyVer
        {
            get
            {
                System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
                System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);
                string version = fvi.FileVersion;
                return version;
            }
        }

        static void Run(Options opts)
        {
            Console.WriteLine($"DLM.IFC.Merge V.{AsmblyVer} 2025 - {DateTime.Now.Year}");
            Console.WriteLine($"Daniel Lins Maciel");
            Console.WriteLine($"daniel.maciel@medabil.com.br");
            var valid = opts.Validate();
            if (!valid)
                return;

            var builder = new IfcMerger(opts);
            foreach (var inFile in Directory.GetFiles(opts.InputFolder))
            {
                if (File.Exists(inFile))
                {
                    var f = new FileInfo(inFile);

                    if (f.Extension.ToLowerInvariant() == ".txt")
                    {
                        Console.WriteLine($"Mapeando arquivos da pasta: ${inFile}");
                        var allLines = File.ReadAllLines(inFile);
                        foreach (var line in allLines)
                        {
                            if (string.IsNullOrEmpty(line))
                                continue;
                            Console.WriteLine($"- Carregando arquivo: ${line}");
                            var fi = new FileInfo(line);
                            builder.MergeFile(fi);
                        }
                    }
                    else if (f.Extension.ToLowerInvariant() == ".ifc")
                    {
                        Console.WriteLine($"Carregando ifc: ${inFile}");
                        builder.MergeFile(f);
                    }
                    else
                    {
                        Console.WriteLine($"Arquivo inválido: ${inFile}");
                    }
                }
                else
                {
                    Console.Error.WriteLine($"Falha ao tentar abrir o arquivo {inFile}");
                }

            }
            Console.WriteLine($"{builder.processed} arquivos unidos. Criando IFC...");
            var file = builder.SaveIfcModel();
            Console.WriteLine($"Criando arquivo IFC... {file.FullName}");
        }
    }
}
