using QAPortal_Backend.Shared.DTOs;

public class VoteResponseDTO
{
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }
    public VoteDTO UserVote { get; set; }
}