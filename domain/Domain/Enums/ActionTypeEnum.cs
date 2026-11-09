using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums;

public enum ActionTypeEnum
{
    StatusChange = 1,
    Reassignment = 2,
    Cancellation = 3,
    Comment = 4,
    PriorityChange = 5,
    Created = 6
}
