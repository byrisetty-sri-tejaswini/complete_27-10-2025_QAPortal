namespace QAPortal_Backend.DataAccessLayer.Entities;

using System.ComponentModel.DataAnnotations.Schema;
public class Answer
{
    public int Id { get; set; }
    public string Content { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; }
    public int? UserId { get; set; }
    public User User { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    // [NotMapped]
    // public int Upvotes => Votes?.Count(v => v.VoteType == "up") ?? 0;

    // [NotMapped]
    // public int Downvotes => Votes?.Count(v => v.VoteType == "down") ?? 0;

    // [NotMapped]
    // public Vote? UserVote { get; set; }

}