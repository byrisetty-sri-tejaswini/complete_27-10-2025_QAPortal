import React, { useEffect } from "react";
import { Link, useNavigate, useLocation } from "react-router-dom";
import { useGetUserProfileQuery, useGetUserQuestionsQuery, useGetUserAnswersQuery } from "../../services/api";
import { useAppSelector, useAuth } from "../../hooks/redux";
import { requestAndSetupPushNotifications } from "../../utils/notifications";


const AdminDashboard: React.FC = () => {

  const navigate = useNavigate();
  const location = useLocation();
  const { isAuthenticated } = useAppSelector((state) => state.auth);
  const token = localStorage.getItem("token");
  const { data: userProfile, isLoading } = useGetUserProfileQuery(undefined, {
    skip: !isAuthenticated,
  });


  useEffect(() => {
    if (isAuthenticated && userProfile) {
      // Small delay to let the page load first
      const timer = setTimeout(() => {
        requestAndSetupPushNotifications();
      }, 1000);
      
      return () => clearTimeout(timer);
    }
  }, [isAuthenticated, userProfile]);


  const {
    data: userQuestions,
    isLoading: questionsLoading,
    error: questionsError
  } = useGetUserQuestionsQuery(userProfile?.id!, {
    skip: !isAuthenticated || !userProfile?.id,
  });

  const {
    data: userAnswers,
    isLoading: answersLoading,
    error: answersError
  } = useGetUserAnswersQuery(userProfile?.id!, {
    skip: !isAuthenticated || !userProfile?.id,
  });
  
  
  useEffect(() => {
    const urlParams = new URLSearchParams(location.search);
    const loginToken = urlParams.get('loginToken');
    if (loginToken) {
      // Clean URL after handling
      navigate('/dashboard', { replace: true });
    }
  }, [location, navigate]);
  
  useEffect(() => {
    if (!token) {
      navigate("/login");
    }
  }, [navigate, token]);

  if (isLoading) return <div className="loading">Loading...</div>;

  return (
    <div className="admin-dashboard">
      <div className="Navbar">
        <h1 className="Title">Q&A Portal Admin Dashboard</h1>
        <div className="links">
          <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
          <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
        </div>
      </div>
      <div className="navigate">
        <Link to="/dashboard/users" className="nav-link">
          List of Users
        </Link>
        <Link to="/dashboard/approval" className="nav-link">
          Post Approval Requests
        </Link>
        <Link to="/dashboard/roleapproval" className="nav-link">
          Role Approval Requests
        </Link>
        <Link to="/admin/questionapproval" className="nav-link">
          Approve Question
        </Link>

      </div>

      <div className="dashboard-content">
        <h2>Welcome to the Dashboard, {userProfile?.username}!</h2>

        {/* User Profile Section */}
        <div className="user-profile-section">
          <h3>Your Profile</h3>
          <div className="profile-details">
            <p><strong>ID:</strong> {userProfile?.id}</p>
            <p><strong>Username:</strong> {userProfile?.username}</p>
            <p><strong>Email:</strong> {userProfile?.email}</p>
            <p><strong>Role:</strong> {userProfile?.role}</p>
            <p><strong>Account Created:</strong> {userProfile?.createdAt ? new Date(userProfile.createdAt).toLocaleDateString() : "N/A"}</p>
          </div>
        </div>
      </div>
      {/* My Questions Section*/}
      <div className="user-questions-section">
        <h3>My Questions</h3>
        {questionsLoading ? (
          <p>Loading your questions...</p>
        ) : questionsError ? (
          <p className="error">Error loading questions: {(questionsError as any).data?.message || 'Unknown error'}</p>
        ) : userQuestions && userQuestions.length > 0 ? (
          <div className="questions-list">
            {userQuestions.map((question: any) => (
              <div key={question.id} className="question-item">
                <h4>{question.title}</h4>
                <p>{question.content}</p>
                <p><small>Posted on: {new Date(question.createdAt).toLocaleDateString()}</small></p>
                <div className="question-status">
                  <span className={`status-badge status-${question.status}`}>
                    {question.status.charAt(0).toUpperCase() + question.status.slice(1)}
                  </span>
                </div>
                {/* {question.status === "approved" && ( */}
                <Link to={`/questions/${question.id}`}>View Details</Link>
                {/* )} */}
              </div>
            ))}
          </div>
        ) : (
          <p>No questions posted yet. <Link to="/questions/add">Create one now!</Link></p>
        )}
      </div>

      {/* New: My Answers Section */}
      <div className="user-answers-section">
        <h3>My Answers</h3>
        {answersLoading ? (
          <p>Loading your answers...</p>
        ) : answersError ? (
          <p className="error">Error loading answers: {(answersError as any).data?.message || 'Unknown error'}</p>
        ) : userAnswers && userAnswers.length > 0 ? (
          <div className="answers-list">
            {userAnswers.map((answer: any) => (
              <div key={answer.id} className="answer-item">
                <p>{answer.content}</p>
                <p><small>Answered on: {new Date(answer.createdAt).toLocaleDateString()}</small></p>
                {answer.questionTitle && <p><strong>Question:</strong> {answer.questionTitle}</p>}
                <Link to={`/questions/${answer.questionId}`}>View Question</Link>
              </div>
            ))}
          </div>
        ) : (
          <p>No answers posted yet. Start answering questions!</p>
        )}
      </div>
    </div>
  );
};

export default AdminDashboard;



