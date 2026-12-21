using Auxiliar.Domain.Core.Attributes;

namespace Auxiliar.Domain.Core.Enum
{
    public enum ExecutionStatusEnum
    {
        [Description("Created")]
        Created = 0,

        [Description("Running")]
        Running,

        [Description("Completed")]
        Completed,

        [Description("Failed")]
        Failed
    }
}