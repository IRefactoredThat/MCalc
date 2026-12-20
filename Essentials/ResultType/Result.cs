using Essentials.ErrorType;

namespace Essentials.ResultType;

/// <summary>
/// Represents the outcome of an operation that can fail: either
/// a <typeparamref name="T"/> value or an <see cref="Error"/>.
/// </summary>
/// <typeparam name="T">The type of the value of a successful operation.</typeparam>
/// <remarks>
/// The <see langword="default"/> instance holds neither and isn't a valid result.
/// </remarks>
public readonly union Result<T>(T, Error) where T : notnull;
