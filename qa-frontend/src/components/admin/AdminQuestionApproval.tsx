import { useState } from "react";
import { useGetPendingQuestionsQuery, useApproveQuestionMutation, useRejectQuestionMutation } from "../../services/api";
import { Link } from "react-router-dom";


const AdminQuestionApproval = () => {
    const { data: pendingQuestions = [], refetch } = useGetPendingQuestionsQuery();
    const [approveQuestion, { isLoading: isApproving, error: approveError }] = useApproveQuestionMutation();
    const [rejectQuestion, { isLoading: isRejecting, error: rejectError }] = useRejectQuestionMutation();
    const [rejectionComments, setRejectionComments] = useState<{ [key: number]: string }>({});


    const handleApprove = async (questionId: number) => {
        try {
            await approveQuestion(questionId).unwrap();
            alert(`User ${questionId} approved successfully!`);
            refetch();

        } catch (err: any) {
            console.error("Approval failed:", err);
            alert(`Failed to approve users question: ${err.status === 405 ? "Method not allowed. Check server configuration." : err.message}`);
        }
    };

    const handleReject = async (questionId: number) => {
        const comment = rejectionComments[questionId] || '';
        if (!comment.trim()) {
            alert('Please provide a rejection comment');
            return;
        }
        try {
            await rejectQuestion({ questionId, comment }).unwrap();
            alert(`User ${questionId} rejected successfully!`);
            setRejectionComments(prev => ({ ...prev, [questionId]: '' }));

        } catch (err: any) {
            console.error("Approval failed:", err);
            alert(`Failed to reject users question: ${err.status === 405 ? "Method not allowed. Check server configuration." : err.message}`);
        }
    };
    const handleCommentChange = (id: number, comment: string) => {
        setRejectionComments(prev => ({ ...prev, [id]: comment }));
    };


    return (
        <div className="admin-approval-container">
            <div className="Navbar">
                <h1 className="Title">Q&A Portal Admin Dashboard</h1>
                <div className="links">
                    <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
                    <Link to="/dashboard"><h3 className="Dashboard">Dashboard</h3></Link>
                    <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
                </div>
            </div>
            <div className="navigate">
                <Link to="/dashboard/users" className="nav-link">
                    List of Users
                </Link>
                <Link to="/dashboard/approval" className="nav-link">
                    Approval Requests
                </Link>
                <Link to="/dashboard/roleapproval" className="nav-link">
                    Role Approval Requests
                </Link>
                <Link to="/admin/questionapproval" className="nav-link">
                    Approve Question
                </Link>

            </div>
            <h2>Question Approval Queue</h2>
            {pendingQuestions.map(q => (
                <div key={q.id} className="approval-card">
                    <h3>{q.title}</h3>
                    <p>{q.content.substring(0, 150)}...</p>
                    <div className="rejection-comment">
                        <label htmlFor={`comment-${q.id}`}>Rejection Comment (required for rejection):</label>
                        <textarea
                            id={`comment-${q.id}`}
                            value={rejectionComments[q.id] || ''}
                            onChange={(e) => handleCommentChange(q.id, e.target.value)}
                            placeholder="Explain why this question is being rejected..."
                            rows={3}
                        />
                    </div>
                    <div className="approval-actions">
                        <button
                            className="btn btn-success"
                            onClick={() => handleApprove(q.id)}
                            disabled={isApproving}
                        >
                            {isApproving ? 'Approving...' : 'Approve'}

                        </button>
                        <button className="btn btn-danger"
                            onClick={() => handleReject(q.id)}
                            disabled={isRejecting}>
                            {isRejecting ? 'Rejecting...' : 'Reject'}
                        </button>
                    </div>
                </div>
            ))}
        </div>
    );
};

export default AdminQuestionApproval;