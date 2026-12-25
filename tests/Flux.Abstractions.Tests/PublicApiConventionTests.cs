using System.Reflection;
using Iyu.Conventions.Testing;
using Xunit;

namespace Flux.Abstractions.Tests;

/// <summary>
/// Every implementation repeats what these contracts declare, so a rule broken here is broken in all of them: a public
/// async method takes a <see cref="CancellationToken"/>, and failure is an exception, not a returned object with a
/// success flag and an error.
/// </summary>
public class PublicApiConventionTests
{
    private static readonly Assembly[] Libraries = [typeof(ITextCompletionService).Assembly];

    [Fact]
    public void PublicAsyncMethods_TakeACancellationToken() => AsyncCancellation.Scan(Libraries).ShouldMatchRoster([]);

    [Fact]
    public void PublicMethods_DoNotReturnResultObjects() => ResultReturns.Scan(Libraries).ShouldMatchRoster([]);

    [Fact]
    public void Scan_SeesThePublicSurface() =>
        Assert.True(ResultReturns.Scan(Libraries).MembersRead > 0, "the scan read no public method");
}
