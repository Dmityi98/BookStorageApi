namespace BookStorage.Domain.Models;

public class Book
{
    public Guid Id { get; set; }
    
    public string Name { get;  set; }
    
    public string Author { get; set; }
    
    public string Genre { get; set; }
    
    public DateTime PublishDate { get; set; }
 
    public string BookPath { get; set; }
    
    public List<Feedback> Feedbacks { get; set; }
    
    public double Rating { get; set; }
    
}