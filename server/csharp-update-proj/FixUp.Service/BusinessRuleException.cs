namespace FixUp.Service
{
    /// <summary>A request the user can correct (invalid input, email already in use). Returned to the client as 400.</summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
