using System;
using System.Collections.Generic;

namespace UnitOfWork.Data.models;

public partial class UserSalary
{
    public int? UserId { get; set; }

    public decimal? Salary { get; set; }

    public decimal? AvgSalary { get; set; }
}
