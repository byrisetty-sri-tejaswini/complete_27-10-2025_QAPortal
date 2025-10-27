namespace QAPortal_Backend.DataAccessLayer.Entities;

public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; }
    public int? AnswerId { get; set; }
    public int UserId { get; set; }
    public int? ParentCommentId { get; set; }
    public int? QuestionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Answer Answer { get; set; }
    public User User { get; set; }
    public Comment ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}