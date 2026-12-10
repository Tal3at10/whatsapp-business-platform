import axios from 'axios';
import type {
  AuthResponse,
  LoginRequest,
  Conversation,
  DashboardStats,
  AssignConversationRequest,
  User
} from '../types';

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_URL,
  headers: {
    'Content-Type': 'application/json'
  }
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export const authApi = {
  login: async (credentials: LoginRequest): Promise<AuthResponse> => {
    const { data } = await api.post<AuthResponse>('/auth/login', credentials);
    return data;
  }
};

export const conversationApi = {
  getAll: async (): Promise<Conversation[]> => {
    const { data } = await api.get<Conversation[]>('/conversations');
    return data;
  },

  getById: async (id: number): Promise<Conversation> => {
    const { data } = await api.get<Conversation>(`/conversations/${id}`);
    return data;
  },

  assign: async (id: number, request: AssignConversationRequest): Promise<void> => {
    await api.post(`/conversations/${id}/assign`, request);
  },

  updateStatus: async (id: number, status: number): Promise<void> => {
    await api.put(`/conversations/${id}/status`, { status });
  },
  
  sendMessage: async (id: number, content: string, templateId?: number): Promise<void> => {
    await api.post(`/conversations/${id}/send`, { content, templateId });
  }
};

export const dashboardApi = {
  getStats: async (): Promise<DashboardStats> => {
    const { data } = await api.get<DashboardStats>('/dashboard/stats');
    return data;
  },

  getAgents: async (): Promise<User[]> => {
    const { data } = await api.get<User[]>('/dashboard/agents');
    return data;
  }
};

export default api;
