export interface UserDTO {
  id: number;
  username: string;
  email: string;
  role: string;
  isApproved: boolean;
  createdAt: string;
  postApprovalStatus:string;
  adminApprovalStatus:string;

}

export interface UserCreateDTO {
  username: string;
  email: string;
  password: string;
  role: string;
}

export interface userUpdateDTO {
  userName?: string;
  email?: string;
  role?: string;
  isApproved?: boolean;
}

export interface UserLoginDTO {
  username: string;
  password: string;
}

export interface ResponseDto {
  token: string;
  role: string;
}

export interface Question {
  id: number;
  title: string;
  content: string;
  userId: number;
  createdAt: string;
  isEnded: boolean;
  username: string;
  answers: Answer[];
  status: 'pending' | 'approved' | 'rejected'
}

export interface AddQuestionDTO {
  title: string;
  content: string;
}

export interface Answer {
  id: number;
  content: string;
  questionId: number;
  userId: number;
  createdAt: string;
  username: string;
  userVote: Vote |null;
  upvotes:number;
  downvotes:number;
  comments?: CommentDTO[];
}

export interface Comment{
  id:number;
  content:string;
  answerId:number;
  userId:number;
  parentCommentId?:number | null;
  createdAt:string;
  replies?: Comment[];
}

export interface CommentDTO{
  id: number;
  content:string;
  answerId:number;
  userId:number;
  username:string;
  parentCommentId?:number | null;
  createdAt:string;
  replies?: CommentDTO[];
}

export interface CreateCommentDTO{
  content:string;
  answerId:number;
  parentCommentId?:number|null;

}

export interface Vote {
  id: number;
  answerId: number;
  userId: number;
  voteType: 'up' | 'down';
  createdAt: string;
}

export interface VoteResponseDTO {
  upvotes: number;
  downvotes: number;
  userVote: Vote | null;
}

export interface VoteRequestDTO {
  voteType: 'up' | 'down' | 'remove';
}

export interface AddAnswerDTO {
  questionId: number;
  content: string;
}

export interface ApprovalRequestDTO {
  id: number;
  userId: number;
  status: string;
  requestedAt: string;
  user: UserDTO;
}

export interface PushSubscriptionKeysDTO {
  p256dh: string;
  auth: string;
}

export interface PushSubscriptionJSON {
  endpoint: string;
  keys: PushSubscriptionKeysDTO;
}

export interface NotificationPayloadDTO {
  title: string;
  body: string;
  icon?: string;
  url?: string;
}