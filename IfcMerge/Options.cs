using CommandLine;
using System.Collections.Generic;
using System.Linq;

namespace IfcMerge
{
    public partial class Options
    {
        [Option('i', "InputFile", Required = true, HelpText = "Pasta de origem onde estão os arquivos IFC.")]
        public string InputFolder { get; set; } = "";

        [Option('o', "OutputFile", Required = false, HelpText = "Nome do arquivo de destino. Não deve estar na mesma pasta.")]
        public string OutputFile { get; set; } = "";

        [Option("RetainOwner", HelpText = "mantém os campos OwnerHistory dos modelos de origem (se possível).")]
        public bool RetainOwner { get; set; } = false;

        [Option("RetainSpatial", HelpText = "mantém a hierarquia espacial dos modelos de origem (se possível).")]
        public bool RetainSpatial { get; set; } = false;

    }

}
