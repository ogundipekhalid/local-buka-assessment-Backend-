using LocalBuka.Domain.Exceptions;

namespace LocalBuka.Domain.Entities;

public class Review : BaseEntity
{
    private Review() { }

    public Review(Guid userId, Guid restaurantId, int rating, string comment)
    {
        if (rating is < 1 or > 5)
            throw new DomainException("Rating must be between 1 and 5.");

        comment = comment?.Trim() ?? "";
        if (comment.Length is 0 or > 1000)
            throw new DomainException("Comment must be 1 to 1000 characters.");

        (UserId, RestaurantId, Rating, Comment) = (userId, restaurantId, rating, comment);
    }

    public Guid UserId { get; private set; }
    public User? User { get; private set; }
    public Guid RestaurantId { get; private set; }
    public int Rating { get; private set; }
    public string Comment { get; private set; } = "";
    
}
