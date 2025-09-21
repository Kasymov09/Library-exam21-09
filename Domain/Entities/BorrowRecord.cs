namespace Domain.Entities;

public class BorrowRecord
{
    public int Id {get; set;}
    public int MemberId {get; set;} //FK
    public int BookId {get; set;} //FK
    public DateTime BorrowDate {get; set;}
    public DateTime? ReturnDate {get; set;}
}