namespace Maktabti.Models.DTOs;

public record BookDetailsModel(Book Book, List<Book> Related);
