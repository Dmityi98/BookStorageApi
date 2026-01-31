using BookStorage.Domain.Models;

namespace BookStorage.Domain.Interface;

public interface IFeedbackRepository
{
    public Task<Feedback> CreateFeedback(Feedback feedback);
}