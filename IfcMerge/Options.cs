using System;
using System.Collections.Generic;

namespace IfcMerge
{
    public partial class Options
    {
        public const string Ajuda =
@"  -i, --InputFile     Obrigatório. Pasta de origem onde estão os arquivos IFC.
  -o, --OutputFile    Nome do arquivo de destino. Não deve estar na mesma pasta.
  --RetainOwner       Mantém os campos OwnerHistory dos modelos de origem (se possível).
  --RetainSpatial     Mantém a hierarquia espacial dos modelos de origem (se possível).
  --help              Mostra esta ajuda.
  --version           Mostra a versão.";

        public string InputFolder { get; set; } = "";
        public string OutputFile { get; set; } = "";
        public bool RetainOwner { get; set; } = false;
        public bool RetainSpatial { get; set; } = false;

        /// <summary>
        /// Lê a linha de comando. Aceita "-i valor", "-ivalor", "--InputFile valor" e "--InputFile=valor"; texto solto é ignorado.
        /// </summary>
        /// <returns>As opções, ou null com os motivos em <paramref name="erros"/>.</returns>
        public static Options? Ler(string[] args, List<string> erros)
        {
            var opcoes = new Options();
            var lidas = new HashSet<string>();

            for (int i = 0; i < args.Length; i++)
            {
                var arg = args[i];
                if (arg.Length < 2 || arg[0] != '-')
                {
                    continue;
                }

                string nome;
                string? valor = null;
                if (arg.StartsWith("--", StringComparison.Ordinal))
                {
                    var igual = arg.IndexOf('=');
                    nome = igual < 0 ? arg.Substring(2) : arg.Substring(2, igual - 2);
                    valor = igual < 0 ? null : arg.Substring(igual + 1);
                }
                else
                {
                    nome = arg[1] == 'i' ? "InputFile" : arg[1] == 'o' ? "OutputFile" : arg.Substring(1);
                    valor = arg.Length > 2 ? arg.Substring(2) : null;
                }

                var temValor = nome == "InputFile" || nome == "OutputFile";
                if (!temValor && nome != "RetainOwner" && nome != "RetainSpatial")
                {
                    erros.Add($"Opção desconhecida: {arg}");
                    continue;
                }
                if (!lidas.Add(nome))
                {
                    erros.Add($"Opção repetida: --{nome}");
                    continue;
                }
                if (temValor && valor == null && i + 1 < args.Length && !(args[i + 1].Length > 1 && args[i + 1][0] == '-'))
                {
                    valor = args[++i];
                }
                if (temValor && string.IsNullOrEmpty(valor))
                {
                    erros.Add($"Faltando dados mínimos para rodar, input: --{nome}");
                    continue;
                }

                switch (nome)
                {
                    case "InputFile": opcoes.InputFolder = valor!; break;
                    case "OutputFile": opcoes.OutputFile = valor!; break;
                    case "RetainOwner": opcoes.RetainOwner = true; break;
                    case "RetainSpatial": opcoes.RetainSpatial = true; break;
                }
            }

            if (!lidas.Contains("InputFile"))
            {
                erros.Add("Faltando dados mínimos para rodar, input: --InputFile");
            }
            return erros.Count == 0 ? opcoes : null;
        }
    }
}
