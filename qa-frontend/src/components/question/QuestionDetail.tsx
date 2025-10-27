import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  useGetQuestionByIdQuery, useAddAnswerMutation,
  useUpdateAnswerMutation, useDeleteAnswerMutation,
  useEndConversationMutation, useGetUserProfileQuery,
  useVoteAnswerMutation, useCreateCommentMutation, useDeleteCommentMutation
} from '../../services/api';
import { useAuth } from '../../hooks/redux';
import { Link } from 'react-router-dom';
import { Answer, CreateCommentDTO } from '../../types';
import CommentComponent from './CommentComponent';

const QuestionDetail: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const [answerContent, setAnswerContent] = useState('');
  const [editingAnswerId, setEditingAnswerId] = useState<number | null>(null);
  const [editContent, setEditContent] = useState<{ content: string }>({ content: '' });
  const [newComment, setNewComment] = useState<{ [key: number]: string }>({});
  const [newReply, setNewReply] = useState<{ [key: number]: string }>({});

  const { data: question, isLoading, error, refetch } = useGetQuestionByIdQuery(Number(id));
  const [addAnswer] = useAddAnswerMutation();
  const [endConversation] = useEndConversationMutation();
  const [editAnswer] = useUpdateAnswerMutation();
  const [deleteAnswer] = useDeleteAnswerMutation();
  const [voteAnswer] = useVoteAnswerMutation();
  const [createComment] = useCreateCommentMutation();
  const [deleteComment] = useDeleteCommentMutation();

  const { data: userProfile } = useGetUserProfileQuery(undefined, {
    skip: !isAuthenticated,
  });

  // Log question data for debugging
  useEffect(() => {
    if (question) {
      console.log("Question data with votes:", question);
    }
  }, [question]);

  const handleAddComment = async (answerId: number, content: string) => {
    if (!isAuthenticated || !userProfile || userProfile.isApproved === false) {
      alert('You must be an approved user to comment. Contact an admin for approval.');
      return;
    }

    try {
      const createCommentDTO: CreateCommentDTO = {
        content,
        answerId,
        parentCommentId: null
      };

      await createComment(createCommentDTO).unwrap();
      setNewComment({ ...newComment, [answerId]: '' });
      refetch();
    } catch (error: any) {
      console.error('Failed to add comment:', error);
      alert(`Failed to add comment: ${error.data?.Message || error.data?.message || 'Unknown error'}`);
    }
  };

  const handleAddReply = async (answerId: number, parentCommentId: number, content: string) => {
    if (!isAuthenticated || !userProfile || userProfile.isApproved === false) {
      alert('You must be an approved user to reply. Contact an admin for approval.');
      return;
    }

    try {
      const createCommentDTO: CreateCommentDTO = {
        content,
        answerId,
        parentCommentId: parentCommentId
      };

      await createComment(createCommentDTO).unwrap();
      setNewReply({ ...newReply, [parentCommentId]: '' });
      refetch();
    } catch (error: any) {
      console.error('Failed to add reply:', error);
      alert(`Failed to add reply: ${error.data?.Message || error.data?.message || 'Unknown error'}`);
    }
  };

  const handleDeleteComment = async (commentId: number) => {
    if (window.confirm("Are you sure you want to delete this comment?")) {
      try {
        await deleteComment(commentId).unwrap();
        refetch();
      } catch (error: any) {
        console.error("Failed to delete comment:", error);
        alert("Failed to delete comment");
      }
    }
  };

  const handleVote = async (answerId: number, voteType: 'up' | 'down') => {
    if (!isAuthenticated) {
      alert('You must be logged in to vote.');
      return;
    }

    if (!question) return;

    const answer = question.answers?.find(a => a.id === answerId);
    if (!answer) return;

    // Prevent voting on own answer
    if (userProfile?.id === answer.userId) {
      alert('You cannot vote on your own answer.');
      return;
    }

    // Determine the current vote state
    const currentUserVote = answer.userVote?.voteType;
    let payloadVoteType: 'up' | 'down' | 'remove' = voteType;

    // If user already voted this way, remove the vote
    if (currentUserVote === voteType) {
      payloadVoteType = 'remove';
    }

    try {
      // Call the vote API
      await voteAnswer({
        answerId,
        voteType: payloadVoteType,
        questionId: Number(id) // Pass question ID for cache invalidation
      }).unwrap();

      // Refetch to get updated data
      refetch();
    } catch (error: any) {
      console.error('Failed to vote:', error);
      alert(`Failed to vote: ${error.data?.Message || error.data?.message || 'Unknown error'}`);
    }
  };

  const handleSubmitAnswer = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!answerContent.trim()) return;

    if (!isAuthenticated || !userProfile || userProfile.isApproved === false) {
      alert('You must be an approved user to post an answer. Contact an admin for approval.');
      return;
    }

    try {
      await addAnswer({
        content: answerContent,
        questionId: Number(id)
      }).unwrap();

      setAnswerContent('');
      refetch();
    } catch (error) {
      console.error('Failed to add answer:', error);
    }
  };

  const handleEndConversation = async () => {
    try {
      const result = await endConversation(Number(id)).unwrap();
      refetch();
    } catch (error: any) {
      console.error('Failed to end conversation:', error);
      alert(`Failed to end conversation: ${error.data?.Message || error.data?.message || 'Unknown error'}`);
    }
  };

  const handleEditAnswer = (answer: Answer) => {
    setEditingAnswerId(answer.id);
    setEditContent({ content: answer.content });
  };

  const handleSaveEditAnswer = async (answerId: number) => {
    if (!editContent.content.trim()) {
      alert("Content is required.");
      return;
    }

    try {
      await editAnswer({
        id: answerId,
        content: editContent.content,
        userId: userProfile?.id,
        questionId: Number(id)
      }).unwrap();
      setEditingAnswerId(null);
      refetch();
    } catch (error: any) {
      console.error("Failed to edit answer:", error);
      alert("Failed to edit answer. Check console for details.");
    }
  };

  const handleDeleteAnswer = async (answerId: number) => {
    if (window.confirm("Are you sure you want to delete this answer?")) {
      try {
        await deleteAnswer(answerId).unwrap();
        refetch();
      } catch (error: any) {
        console.error("Failed to delete answer:", error);
        alert("Failed to delete answer");
      }
    }
  };

  // Add this function before the QuestionDetail component
  const buildCommentTree = (comments: any[]): any[] => {
    if (!comments || comments.length === 0) return [];

    // Create a map for quick lookup
    const commentMap = new Map();
    const rootComments: any[] = [];

    // First pass: create map and initialize replies array
    comments.forEach(comment => {
      commentMap.set(comment.id, { ...comment, replies: [] });
    });

    // Second pass: build the tree structure
    comments.forEach(comment => {
      const commentWithReplies = commentMap.get(comment.id);

      if (comment.parentCommentId === null) {
        // This is a root comment
        rootComments.push(commentWithReplies);
      } else {
        // This is a reply, add it to parent's replies array
        const parent = commentMap.get(comment.parentCommentId);
        if (parent) {
          parent.replies.push(commentWithReplies);
        }
      }
    });

    return rootComments;
  };

  if (isLoading) return <div className="loading">Loading question...</div>;
  if (error) return <div className="error">Error loading question</div>;
  if (!question) return <div>Question not found</div>;

  const isAdmin = userProfile?.role === 'Admin';
  const isQuestionOwner = userProfile?.id === question.userId;
  const canShowEndButton = isAdmin || isQuestionOwner;
  const canAskAnswer = isAdmin || (isAuthenticated && userProfile?.isApproved === true);

  return (
    <div className="MainContainer">
      <div className="Navbar">
        <h1 className="Title">Q&A Portal</h1>
        <div className="links">
          <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
          <Link to="/dashboard"><h3 className="Dashboard">Dashboard</h3></Link>
          {isAuthenticated && <Link to="/logout"><h3 className="Logout">Logout</h3></Link>}
        </div>
      </div>

      <div className="question-detail-container">
        <button onClick={() => navigate(-1)} className="back-button">
          ← Back to Questions
        </button>

        <div className="question-header">
          <h1>{question.title}</h1>
          <div className="question-meta">
            <span>By {question.username}</span>
            <span>•</span>
            <span>{new Date(question.createdAt).toLocaleDateString()}</span>
            {question.isEnded && <span className="conversation-ended">• Conversation Ended</span>}
          </div>
        </div>

        <div className="question-content">
          <p>{question.content}</p>
        </div>

        {canShowEndButton && !question.isEnded && (
          <div className="admin-actions">
            <button onClick={handleEndConversation} className="end-conversation-btn">
              End Conversation
            </button>
          </div>
        )}

        <div className="answers-section">
          <h2>Answers ({question.answers?.length || 0})</h2>

          {question.answers?.map((answer) => {
            const isAnswerOwner = isAuthenticated && userProfile?.id === answer.userId;
            const canEditAnswer = isAdmin || (isAuthenticated && isAnswerOwner);
            const canDeleteAnswer = isAdmin || (isAuthenticated && isAnswerOwner);

            const hasUpvoted = answer.userVote?.voteType === 'up';
            const hasDownvoted = answer.userVote?.voteType === 'down';

            return (
              <div key={answer.id} className="answer-card">
                {editingAnswerId === answer.id ? (
                  <div className="answer-edit-form">
                    <textarea
                      value={editContent.content}
                      onChange={(e) => setEditContent({ content: e.target.value })}
                      placeholder="Edit your answer here..."
                      rows={4}
                      className="edit-textarea"
                    />
                    <div className="edit-actions">
                      <button onClick={() => handleSaveEditAnswer(answer.id)} className="btn btn-success">
                        Save
                      </button>
                      <button onClick={() => setEditingAnswerId(null)} className="cancel-btn">
                        Cancel
                      </button>
                    </div>
                  </div>
                ) : (
                  <>
                    <div className="answer-content">
                      <p>{answer.content}</p>
                    </div>
                    <div className="answer-meta">
                      <span>By {answer.username}</span>
                      <span>•</span>
                      <span>{new Date(answer.createdAt).toLocaleDateString()}</span>
                    </div>

                    <div className="vote-section">
                      <button
                        className={`vote-btn upvote-btn ${hasUpvoted ? 'active' : ''}`}
                        onClick={() => handleVote(answer.id, 'up')}
                        disabled={!isAuthenticated || isAnswerOwner}
                        aria-label="Upvote"
                      >
                        ▲
                      </button>
                      <div className="vote-count">
                        <span className="upvote-count">{answer.upvotes || 0}</span>
                      </div>
                      <button
                        className={`vote-btn downvote-btn ${hasDownvoted ? 'active' : ''}`}
                        onClick={() => handleVote(answer.id, 'down')}
                        disabled={!isAuthenticated || isAnswerOwner}
                        aria-label="Downvote"
                      >
                        ▼
                      </button>
                      <div className="vote-count">
                        <span className="downvote-count">{answer.downvotes || 0}</span>
                      </div>
                    </div>

                    {/* Add comments section */}
                    <div className="comments-section">
                      <h3>Comments ({answer.comments?.length || 0})</h3>

                      {/* Add comment form */}
                      <div className="add-comment-form">
                        <textarea
                          value={newComment[answer.id] || ''}
                          onChange={(e) => setNewComment({ ...newComment, [answer.id]: e.target.value })}
                          placeholder="Add a comment..."
                          rows={2}
                        />
                        <button className='btn btn-primary'
                          onClick={() => handleAddComment(answer.id, newComment[answer.id])}
                          disabled={!isAuthenticated || !newComment[answer.id]?.trim()}
                        >
                          Post Comment
                        </button>
                      </div>



                      {/* Display replies */}
                      <div className="comments-list">
                        {buildCommentTree(answer.comments || []).map((comment) => (
                          <div key={comment.id} className="comment-thread-box">
                            <CommentComponent
                              comment={comment}
                              answerId={answer.id}
                              newReply={newReply}
                              setNewReply={setNewReply}
                              handleAddReply={handleAddReply}
                              handleDeleteComment={handleDeleteComment}
                              isAuthenticated={isAuthenticated}
                              userProfile={userProfile}
                            />
                          </div>
                        ))}
                      </div>
                    </div>

                    {!question.isEnded && (canEditAnswer || canDeleteAnswer) && (
                      <div className="answer-actions">
                        {canEditAnswer && (
                          <button
                            onClick={() => handleEditAnswer(answer)}
                            disabled={editingAnswerId === answer.id}
                            className="btn btn-primary"
                          >
                            {editingAnswerId === answer.id ? "Editing..." : "Edit"}
                          </button>
                        )}
                        {canDeleteAnswer && (
                          <button
                            onClick={() => handleDeleteAnswer(answer.id)}
                            disabled={editingAnswerId === answer.id}
                            className="btn btn-danger"
                          >
                            {editingAnswerId === answer.id ? "Deleting..." : "Delete"}
                          </button>
                        )}
                      </div>
                    )}
                  </>
                )}
              </div>
            );
          })}

          {(!question.answers || question.answers.length === 0) && (
            <p className="no-answers">No answers yet. Be the first to answer!</p>
          )}
        </div>
        {
          canAskAnswer && (
            <form onSubmit={handleSubmitAnswer} className="answer-form">
              <h3>Your Answer</h3>
              <textarea
                value={answerContent}
                onChange={(e) => setAnswerContent(e.target.value)}
                placeholder="Write your answer here..."
                rows={5}
                required
              />
              <button type="submit" className="submit-answer-btn">
                Post Answer
              </button>
            </form>
          )
        }
        {
          question.isEnded && (
            <div className="conversation-ended-message">
              <p>This conversation has been ended. No new answers can be added.</p>
            </div>
          )
        }

        {
          !userProfile && (
            <div className="login-prompt">
              <p>Please <Link to="/login">login</Link> to answer this question.</p>
            </div>
          )
        }
      </div>
    </div>
  );
};

export default QuestionDetail;