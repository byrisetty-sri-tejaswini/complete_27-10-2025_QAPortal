import React from 'react';

interface CommentComponentProps {
  comment: any;
  answerId: number;
  newReply: { [key: number]: string };
  setNewReply: React.Dispatch<React.SetStateAction<{ [key: number]: string }>>;
  handleAddReply: (answerId: number, parentCommentId: number, content: string) => void;
  handleDeleteComment: (commentId: number) => void;
  isAuthenticated: boolean;
  userProfile?: { id: number; role: string } | null;
}

const CommentComponent: React.FC<CommentComponentProps> = ({
  comment,
  answerId,
  newReply,
  setNewReply,
  handleAddReply,
  handleDeleteComment,
  isAuthenticated,
  userProfile,
}) => {
  const isAdmin = userProfile?.role === 'Admin';
  const isCommentOwner = userProfile?.id === comment.userId;
  const canDelete = isAuthenticated && (isCommentOwner || isAdmin);

  return (
    <div className="comment-card">
      <div className="comment-header" >
        <span className="comment-username"> By {comment.username}</span>
        <span className="comment-date">{new Date(comment.createdAt).toLocaleDateString()}</span>
      </div>
      <div className="comment-content">
        <p>{comment.content}</p>
      </div>

      {/* Reply form */}
      <div className="reply-form">
        <textarea
          value={newReply[comment.id] || ''}
          onChange={(e) => setNewReply({ ...newReply, [comment.id]: e.target.value })}
          placeholder="Write a reply..."
          rows={2}
        />
        <div className='rndbtn'>
          <button className='replybtn'
            onClick={() => handleAddReply(answerId, comment.id, newReply[comment.id])}
            disabled={!isAuthenticated || !newReply[comment.id]?.trim()}
          >
            Reply
          </button>

          {canDelete && (
            <button
              onClick={() => handleDeleteComment(comment.id)}
              className="delete-comment-btn"
            >
              Delete
            </button>
          )}
        </div>
      </div>

      {comment.replies && comment.replies.length > 0 && (
        <div className="replies-section">
          {comment.replies.map((reply: any) => (
            <CommentComponent
              key={reply.id}
              comment={reply}
              answerId={answerId}
              newReply={newReply}
              setNewReply={setNewReply}
              handleAddReply={handleAddReply}
              handleDeleteComment={handleDeleteComment}
              isAuthenticated={isAuthenticated}
              userProfile={userProfile}
            />
          ))}
        </div>
      )}
    </div>
  );
};

export default CommentComponent;