using LocalBuka.Domain.Entities;
using LocalBuka.Domain.Exceptions;
using Xunit;

public class ReviewTests
{
    [Theory]
    [InlineData(0, "Good")]
    [InlineData(6, "Good")]
    [InlineData(4, "   ")]
    public void Rejects_invalid_review(int rating, string comment) =>
        Assert.Throws<DomainException>(() => new Review(Guid.NewGuid(), Guid.NewGuid(), rating, comment));

    [Fact]
    public void Trims_comment() => Assert.Equal("Great", new Review(Guid.NewGuid(), Guid.NewGuid(), 5, " Great ").Comment);
}
