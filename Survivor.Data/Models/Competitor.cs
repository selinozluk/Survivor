using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survivor.Data.Models;

public class Competitor : BaseEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}

