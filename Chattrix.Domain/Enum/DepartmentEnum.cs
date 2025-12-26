using System.ComponentModel;

namespace Chattrix.Domain.Enum
{
    public enum DepartmentEnum
    {
        [Description("None")]
        None = 0,
        [Description("Engineer")]
        Engineer = 1,
        [Description("Special Engineer")]
        SpecialEngineer = 2,
        [Description("Quality Manager")]
        QualityManager = 3,
    }
}
