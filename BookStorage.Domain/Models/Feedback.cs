namespace BookStorage.Domain.Models;

public class Feedback
{
    public Guid Id { get; set; }
    
    public Guid BookId { get; set; }
    
    public string FeedbackText { get; set; }
    
    public int Evalution { get; set; }
}