using BookStorage.Domain.Models;

namespace BookStorage.Domain.Interface;

public interface IBookRepository
{
    // Добавление книги
    public Task<Book> AddBook(Book book); 
    
    // Получение книги по автору
    public Task<Book> GetBookByAuthor(string author);
    
    // Получение книги по названию
    public Task<Book> GetBookByTitle(string title);
    
    // Получение списка книг по автору 
    public Task<List<Book>> GetBooksByAuthor(string author);
    
    // Получение книг по жанру
    public Task<List<Book>> GetBooksByGenre(string genre);
    
    // Обновление книги
    public Task<bool>  UpdateBook(Book book);

}