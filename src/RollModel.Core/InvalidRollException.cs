namespace RollModel.Core;

/// <summary>A roll request breaks the rules. Front ends show the message unchanged.</summary>
public sealed class InvalidRollException(string message) : Exception(message);
