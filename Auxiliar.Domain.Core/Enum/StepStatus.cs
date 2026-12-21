using Auxiliar.Domain.Core.Attributes;

namespace Auxiliar.Domain.Core.Enum
{
    public enum StepStatusEnum
    {
        [Description("Pending")]
        Pending = 0,

        [Description("Running")]
        Running,

        [Description("Completed")]
        Completed,

        [Description("Failed")]
        Failed
    }
}
