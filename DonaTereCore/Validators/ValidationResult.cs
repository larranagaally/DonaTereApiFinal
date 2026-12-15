using System.Collections.Generic;

namespace DoñaTere.Core.Validators;

public class ValidationResult
{
    public List<string> Error { get; set; } = new List<string>();
    public bool IsValid => Error.Count == 0;
}