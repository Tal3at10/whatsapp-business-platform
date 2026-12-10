export enum UserRole {
  Admin = 1,
  Agent = 2
}

export enum ConversationStatus {
  Open = 1,
  InProgress = 2,
  Resolved = 3,
  Closed = 4
}

export enum MessageDirection {
  Incoming = 1,
  Outgoing = 2
}

export enum MessageStatus {
  Pending = 1,
  Sent = 2,
  Delivered = 3,
  Read = 4,
  Failed = 5
}

export interface User {
  id: number;
  email: string;
  name: string;
  role: UserRole;
}

export interface AuthResponse {
  token: string;
  user: User;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface Customer {
  id: number;
  phoneNumber: string;
  name: string;
}

export interface Message {
  id: number;
  conversationId: number;
  messageId: string;
  direction: MessageDirection;
  content: string;
  status: MessageStatus;
  timestamp: string;
  senderId?: number;
  senderName?: string;
}

export interface Conversation {
  id: number;
  customerId: number;
  customerName: string;
  customerPhone: string;
  assignedAgentId?: number;
  assignedAgentName?: string;
  status: ConversationStatus;
  lastMessageAt?: string;
  createdAt: string;
  messages: Message[];
}

export interface AgentStat {
  agentId: number;
  agentName: string;
  conversationCount: number;
  averageFirstResponseTime?: number;
}

export interface DashboardStats {
  totalConversations: number;
  openConversations: number;
  closedConversations: number;
  totalIncomingMessages: number;
  totalOutgoingMessages: number;
  agentStats: AgentStat[];
}

export interface SendMessageRequest {
  conversationId: number;
  content: string;
  templateId?: number;
}

export interface AssignConversationRequest {
  agentId: number;
}
