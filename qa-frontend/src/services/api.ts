import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import type { RootState } from '../store/store';
import { logout } from '../store/slices/authSlice';
import {
  UserDTO, UserCreateDTO, UserLoginDTO, ResponseDto, Question, Answer,
  ApprovalRequestDTO, userUpdateDTO, Vote, VoteResponseDTO, CommentDTO, CreateCommentDTO
} from '../types';

// Enhanced base query with error handling and Redux-based token
export const apiSlice = createApi({
  baseQuery: fetchBaseQuery({
    baseUrl: 'http://localhost:5085/api',
    prepareHeaders: (headers) => {
      const token = localStorage.getItem('token');
      if (token) {
        headers.set('authorization', `Bearer ${token}`);
      }
      return headers;
    },
  }),

tagTypes: ['User', 'Question', 'Answer', 'Vote', 'Comment'],
  endpoints: (builder) => ({
    register: builder.mutation<UserDTO, UserCreateDTO>({
      query: (userData) => ({
        url: '/Auth/register',
        method: 'POST',
        body: userData,
      }),
    }),

    login: builder.mutation<ResponseDto, UserLoginDTO>({
      query: (loginData) => ({
        url: '/auth/login',
        method: 'POST',
        body: loginData,
      }),
      invalidatesTags: ['User', 'Question', 'Answer']
    }),

    getUserProfile: builder.query<UserDTO, void>({
      query: () => '/User/profile',
      providesTags: ['User'],
    }),

    getAllUsers: builder.query<UserDTO[], void>({
      query: () => '/User',
      providesTags: ['User'],
    }),

    getQuestions: builder.query<Question[], void>({
      query: () => '/Question/only',
      providesTags: ['Question'],
    }),

    getQuestionById: builder.query<Question, number>({
      query: (id) => `/Question/${id}`,
      providesTags: (result, error, id) => [{ type: 'Question', id }],
      transformResponse: (response: Question) => {
        return {
          ...response,
          answers: response.answers?.map(answer => ({
            ...answer,
            upvotes: answer.upvotes || 0,
            downvotes: answer.downvotes || 0
          })) || []
        };
      }
    }),

    addQuestion: builder.mutation<Question, { title: string; content: string }>({
      query: (questionData) => ({
        url: '/Question',
        method: 'POST',
        body: questionData,
      }),
      invalidatesTags: ['Question'],
    }),

    updateQuestion: builder.mutation<void, { id: number; title: string; content: string }>({
      query: ({ id, title, content }) => ({
        url: `/Question/${id}`,
        method: 'PUT',
        body: { title, content },
      }),
      invalidatesTags: ['Question'],
    }),

    deleteQuestion: builder.mutation<void, number>({
      query: (id) => ({
        url: `/Question/${id}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Question'],
    }),

    addAnswer: builder.mutation<Answer, { content: string, questionId: number }>({
      query: ({ content, questionId }) => ({
        url: `/Answer/${questionId}`,
        method: 'POST',
        body: { content },
      }),
      invalidatesTags: ['Question'],
    }),

    endConversation: builder.mutation<void, number>({
      query: (id) => ({
        url: `/Question/${id}/end`,
        method: 'POST',
      }),
      invalidatesTags: ['Question'],
    }),

    // Admin endpoints
    updateAnswer: builder.mutation<void, { id: number; content: string; userId?: number; questionId?: number }>({
      query: ({ id, content, userId, questionId }) => ({
        url: `/Answer/${id}`,
        method: 'PUT',
        body: { content, userId, questionId },
      }),
      invalidatesTags: ['Answer'],
    }),

    deleteAnswer: builder.mutation<void, number>({
      query: (id) => ({
        url: `/Answer/${id}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Answer'],
    }),

    // Approving user post request by admin
    approveUser: builder.mutation<any, number>({
      query: (userId) => ({
        url: `/User/approve/${userId}`,
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    // User sending post request to admin
    sendPostRequest: builder.mutation<void, void>({
      query: () => ({
        url: '/user/request-post-approval',
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    // User requesting admin access
    requestAdminApproval: builder.mutation<void, void>({
      query: () => ({
        url: '/approval/request-admin',
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    // User role requests (visible in admin dashboard)
    getPendingRoleRequests: builder.query<ApprovalRequestDTO[], void>({
      query: () => '/approval/pending-role-requests',
      providesTags: ['User'],
    }),

    // Admin gets post approval requests
    getUsersForApproval: builder.query<UserDTO[], void>({
      query: () => '/User/approval',
      providesTags: ['User'],
    }),

    approveAdminRequest: builder.mutation<void, number>({
      query: (approvalId) => ({
        url: `/approval/approve-admin/${approvalId}`,
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    // Admin add user
    addUser: builder.mutation<UserDTO, UserCreateDTO>({
      query: (userData) => ({
        url: '/User/adduser',
        method: 'POST',
        body: userData,
      }),
      invalidatesTags: ['User'],
    }),

    // Admin updates user
    updateUser: builder.mutation<UserDTO, { id: number, userData: userUpdateDTO }>({
      query: ({ id, userData }) => ({
        url: `/User/${id}`,
        method: 'PUT',
        body: userData,
      }),
      invalidatesTags: ['User'],
    }),

    // Admin deletes user
    deleteUser: builder.mutation<void, number>({
      query: (id) => ({
        url: `/User/${id}`,
        method: 'DELETE'
      }),
      invalidatesTags: ['User'],
    }),

    // Get user's questions
    getUserQuestions: builder.query<Question[], number>({
      query: (userId) => `/User/${userId}/questions`,
      providesTags: ['Question'],
    }),

    // Get user's answers
    getUserAnswers: builder.query<Answer[], number>({
      query: (userId) => `/User/${userId}/answers`,
      providesTags: ['Answer'],
    }),

    getPendingQuestions: builder.query<Question[], void>({
      query: () => '/Question/pending',
      providesTags: ['Question'],
    }),

    approveQuestion: builder.mutation<void, number>({
      query: (questionId) => ({
        url: '/Question/status',
        method: 'PUT',
        body: { questionId, status: 'approved' },
      }),
      invalidatesTags: ['Question'],
    }),

    rejectQuestion: builder.mutation<void, { questionId: number, comment: string }>({
      query: ({ questionId, comment }) => ({
        url: '/Question/status',
        method: 'PUT',
        body: { questionId, status: 'rejected', rejectionComment: comment },
      }),
      invalidatesTags: ['Question'],
    }),

    voteAnswer: builder.mutation<VoteResponseDTO, { answerId: number, voteType: 'up' | 'down' | 'remove', questionId: number }>({
      query: ({ answerId, voteType }) => ({
        url: `Vote/answer/${answerId}`,
        method: 'POST',
        body: { voteType },
      }),
      invalidatesTags: (result, error, { questionId }) => [
        { type: 'Question', id: questionId },
        { type: 'Vote' }
      ],
      async onQueryStarted({ answerId, voteType, questionId }, { dispatch, queryFulfilled }) {
        const patchResult = dispatch(
          apiSlice.util.updateQueryData('getQuestionById', questionId, (draft) => {
            const answer = draft.answers.find(a => a.id === answerId);
            if (!answer) return;

            if (voteType === 'up') {
              if (answer.userVote?.voteType === 'down') {
                answer.downvotes = Math.max(0, (answer.downvotes || 0) - 1);
              }
              answer.upvotes = (answer.upvotes || 0) + 1;
              answer.userVote = {
                ...answer.userVote,
                voteType: 'up',
                answerId: answerId,
                userId: answer.userVote?.userId || 0,
                createdAt: answer.userVote?.createdAt || new Date().toISOString()
              } as Vote;
            } else if (voteType === 'down') {
              if (answer.userVote?.voteType === 'up') {
                answer.upvotes = Math.max(0, (answer.upvotes || 0) - 1);
              }
              answer.downvotes = (answer.downvotes || 0) + 1;
              answer.userVote = {
                ...answer.userVote,
                voteType: 'down',
                answerId: answerId,
                userId: answer.userVote?.userId || 0,
                createdAt: answer.userVote?.createdAt || new Date().toISOString()
              } as Vote;
            } else if (voteType === 'remove') {
              if (answer.userVote?.voteType === 'up') {
                answer.upvotes = Math.max(0, (answer.upvotes || 0) - 1);
              } else if (answer.userVote?.voteType === 'down') {
                answer.downvotes = Math.max(0, (answer.downvotes || 0) - 1);
              }
              answer.userVote = null;
            }
          })
        );

        try {
          await queryFulfilled;
        } catch {
          patchResult.undo();
        }
      }
    }),

    getAnswerVotes: builder.query<{ upvotes: number; downvotes: number; userVote: Vote | null }, number>({
      query: (answerId) => `/Vote/answer/${answerId}`,
      providesTags: (result, error, answerId) => [{ type: 'Vote', id: answerId }],
    }),

    getCommentsByAnswerId: builder.query<CommentDTO[], number>({
      query: (answerId) => `/Comment/answer/${answerId}`,
      providesTags: (result, error, answerId) => [{ type: 'Comment', id: answerId }],
    }),

    createComment: builder.mutation<CommentDTO, CreateCommentDTO>({
      query: (createCommentDTO) => ({
        url: '/Comment',
        method: 'POST',
        body: createCommentDTO,
      }),
      invalidatesTags: (result, error, arg) => [
        { type: 'Comment', id: arg.answerId },
        { type: 'Answer' }
      ],
    }),

    deleteComment: builder.mutation<void, number>({
      query: (commentId) => ({
        url: `/Comment/${commentId}`,
        method: 'DELETE',
      }),
      invalidatesTags: (result, error, commentId) => [
        { type: 'Comment', id: commentId },
        { type: 'Answer' }
      ],
    }),

    getVapidPublicKey: builder.query<{ publicKey: string }, void>({
      query: () => '/notification/vapid-public-key',
    }),

    subscribeToPush: builder.mutation<void, PushSubscriptionJSON>({
      query: (subscription) => ({
        url: '/notification/subscribe',
        method: 'POST',
        body: subscription,
      }),
    }),

    unsubscribeFromPush: builder.mutation<void, { endpoint: string }>({
      query: (data) => ({
        url: '/notification/unsubscribe',
        method: 'POST',
        body: data.endpoint,
      }),
    }),

    getNotificationPreference: builder.query<{ notificationsEnabled: boolean }, void>({
      query: () => '/notification/preference',
    }),

    // Optional: for testing
    // sendTestNotification: builder.mutation<void, void>({
    //   query: () => ({
    //     url: '/notification/test',
    //     method: 'POST',
    //   }),
    // }),
  }),
});

// Export hooks
export const {
  useRegisterMutation,
  useLoginMutation,
  useSendPostRequestMutation,
  useGetUserProfileQuery,
  useGetQuestionsQuery,
  useAddQuestionMutation,
  useGetQuestionByIdQuery,
  useUpdateQuestionMutation,
  useDeleteQuestionMutation,
  useAddAnswerMutation,
  useEndConversationMutation,
  useUpdateAnswerMutation,
  useDeleteAnswerMutation,
  useGetAllUsersQuery,
  useGetUsersForApprovalQuery,
  useApproveUserMutation,
  useRequestAdminApprovalMutation,
  useGetPendingRoleRequestsQuery,
  useApproveAdminRequestMutation,
  useAddUserMutation,
  useUpdateUserMutation,
  useDeleteUserMutation,
  useGetUserQuestionsQuery,
  useGetUserAnswersQuery,
  useGetPendingQuestionsQuery,
  useApproveQuestionMutation,
  useRejectQuestionMutation,
  useVoteAnswerMutation,
  useGetAnswerVotesQuery,
  useGetCommentsByAnswerIdQuery,
  useCreateCommentMutation,
  useDeleteCommentMutation,
  useGetVapidPublicKeyQuery,
  useSubscribeToPushMutation,
  useUnsubscribeFromPushMutation,
  useGetNotificationPreferenceQuery,
  // useSendTestNotificationMutation,
} = apiSlice;