using Auxiliar.Domain.Core.Attributes;

namespace Auxiliar.Domain.Core.Enum
{
    public enum ArtifactTypeEnum
    {
        [Description("Markdown")]
        Markdown,

        [Description("JSON")]
        JSON,

        [Description("CSharpCode")]
        CSharpCode,

        [Description("TypeScriptCode")]
        TypeScriptCode,

        [Description("SQL")]
        SQL,

        [Description("Diagram")]
        Diagram,

        [Description("Other")]
        Other
    }
}