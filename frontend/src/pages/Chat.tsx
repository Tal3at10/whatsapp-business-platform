import { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { Send, ArrowRight, User, AlertCircle, Check, CheckCheck, Users } from 'lucide-react';
import { conversationApi, dashboardApi } from '../services/api';
import { getUser } from '../utils/auth';
import { UserRole } from '../types';
import type { Conversation, Message, MessageStatus, User as UserType } from '../types';
import { format } from 'date-fns';
import { ar } from 'date-fns/locale';

interface ChatProps {
  conversation: Conversation;
  onUpdate: () => void;
}

export const Chat = ({ conversation, onUpdate }: ChatProps) => {
  const [messages, setMessages] = useState<Message[]>(conversation.messages || []);
  const [newMessage, setNewMessage] = useState('');
  const [sending, setSending] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [showAssignModal, setShowAssignModal] = useState(false);
  const [agents, setAgents] = useState<UserType[]>([]);
  const [selectedAgent, setSelectedAgent] = useState<number>(conversation.assignedAgentId || 0);
  const [assigning, setAssigning] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);
  const navigate = useNavigate();
  const user = getUser();
  const isAdmin = user?.role === UserRole.Admin;

  useEffect(() => {
    setMessages(conversation.messages || []);
    scrollToBottom();
    if (isAdmin) {
      loadAgents();
    }
  }, [conversation]);

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  const loadAgents = async () => {
    try {
      const agentsList = await dashboardApi.getAgents();
      setAgents(agentsList);
    } catch (err) {
      console.error('فشل تحميل قائمة الموظفين');
    }
  };

  const handleAssignConversation = async () => {
    if (!selectedAgent) {
      setError('الرجاء اختيار موظف');
      return;
    }

    setAssigning(true);
    setError(null);
    try {
      await conversationApi.assign(conversation.id, { agentId: selectedAgent });
      setShowAssignModal(false);
      onUpdate();
    } catch (err) {
      setError('فشل في تعيين المحادثة');
    } finally {
      setAssigning(false);
    }
  };

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  const handleSendMessage = async () => {
    if (!newMessage.trim()) return;

    const lastMessageTime = conversation.lastMessageAt 
      ? new Date(conversation.lastMessageAt).getTime()
      : 0;
    const hoursSinceLastMessage = (Date.now() - lastMessageTime) / (1000 * 60 * 60);

    if (hoursSinceLastMessage > 24) {
      setError('لا يمكن إرسال رسائل بعد مرور 24 ساعة من آخر رسالة واردة');
      return;
    }

    try {
      setSending(true);
      setError(null);
      await conversationApi.sendMessage(conversation.id, newMessage);
      setNewMessage('');
      
      const updated = await conversationApi.getById(conversation.id);
      setMessages(updated.messages || []);
      onUpdate();
    } catch (err: any) {
      setError(err.response?.data?.message || 'حدث خطأ أثناء إرسال الرسالة');
    } finally {
      setSending(false);
    }
  };

  const handleKeyPress = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      handleSendMessage();
    }
  };

  const getMessageStatusIcon = (status: MessageStatus) => {
    switch (status) {
      case 1:
        return <Check size={14} className="text-gray-400" />;
      case 2:
        return <Check size={14} className="text-gray-400" />;
      case 3:
        return <CheckCheck size={14} className="text-gray-400" />;
      case 4:
        return <CheckCheck size={14} className="text-blue-500" />;
      case 5:
        return <AlertCircle size={14} className="text-red-500" />;
      default:
        return null;
    }
  };

  const formatMessageTime = (timestamp: string) => {
    return format(new Date(timestamp), 'HH:mm', { locale: ar });
  };

  return (
    <div className="flex flex-col h-full w-full">
      {/* Chat Header */}
      <div className="flex items-center justify-between p-4 border-b bg-gray-50">
        <div className="flex items-center gap-3">
          <button
            onClick={() => navigate('/inbox')}
            className="md:hidden p-2 hover:bg-gray-200 rounded-lg"
          >
            <ArrowRight size={20} />
          </button>
          <div className="bg-green-100 p-2 rounded-full">
            <User size={24} className="text-green-700" />
          </div>
          <div>
            <h2 className="font-semibold text-gray-900">{conversation.customerName}</h2>
            <p className="text-sm text-gray-500">{conversation.customerPhone}</p>
          </div>
        </div>
        <div className="flex items-center gap-3">
          {conversation.assignedAgentName && (
            <div className="text-sm text-gray-600">
              الموظف: {conversation.assignedAgentName}
            </div>
          )}
          {isAdmin && (
            <button
              onClick={() => setShowAssignModal(true)}
              className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
            >
              <Users size={18} />
              <span>إسناد</span>
            </button>
          )}
        </div>
      </div>

      {/* Messages Area */}
      <div className="flex-1 overflow-y-auto p-4 space-y-4 bg-gray-50">
        {messages.length === 0 ? (
          <div className="flex items-center justify-center h-full text-gray-500">
            <p>لا توجد رسائل في هذه المحادثة</p>
          </div>
        ) : (
          messages.map((message) => (
            <div
              key={message.id}
              className={`flex ${message.direction === 2 ? 'justify-start' : 'justify-end'}`}
            >
              <div
                className={`max-w-[70%] rounded-lg px-4 py-2 ${
                  message.direction === 1
                    ? 'bg-white border border-gray-200 text-gray-900'
                    : 'bg-green-600 text-white'
                }`}
              >
                {message.senderName && message.direction === 2 && (
                  <p className="text-xs font-semibold text-green-700 mb-1">
                    {message.senderName}
                  </p>
                )}
                <p className="text-sm whitespace-pre-wrap break-words">{message.content}</p>
                <div className="flex items-center justify-end gap-1 mt-1">
                  <span className={`text-xs ${message.direction === 1 ? 'text-gray-500' : 'text-white opacity-75'}`}>
                    {formatMessageTime(message.timestamp)}
                  </span>
                  {message.direction === 2 && getMessageStatusIcon(message.status)}
                </div>
              </div>
            </div>
          ))
        )}
        <div ref={messagesEndRef} />
      </div>

      {/* Error Message */}
      {error && (
        <div className="px-4 py-2 bg-red-50 border-t border-red-200">
          <p className="text-sm text-red-700 flex items-center gap-2">
            <AlertCircle size={16} />
            {error}
          </p>
        </div>
      )}

      {/* Message Input */}
      <div className="p-4 border-t bg-white">
        <div className="flex gap-2">
          <input
            type="text"
            value={newMessage}
            onChange={(e) => setNewMessage(e.target.value)}
            onKeyPress={handleKeyPress}
            placeholder="اكتب رسالتك هنا..."
            disabled={sending}
            className="flex-1 px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-green-500 focus:border-transparent disabled:bg-gray-100"
          />
          <button
            onClick={handleSendMessage}
            disabled={sending || !newMessage.trim()}
            className="bg-green-600 text-white px-6 py-2 rounded-lg hover:bg-green-700 disabled:opacity-50 disabled:cursor-not-allowed transition flex items-center gap-2"
          >
            <Send size={20} />
            <span className="hidden sm:inline">إرسال</span>
          </button>
        </div>
      </div>

      {/* Assignment Modal */}
      {showAssignModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg shadow-xl p-6 max-w-md w-full mx-4">
            <h3 className="text-xl font-semibold text-gray-900 mb-4">إسناد المحادثة</h3>
            
            <div className="mb-4">
              <label className="block text-sm font-medium text-gray-700 mb-2">
                اختر الموظف
              </label>
              <select
                value={selectedAgent}
                onChange={(e) => setSelectedAgent(Number(e.target.value))}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                disabled={assigning}
              >
                <option value={0}>-- اختر موظف --</option>
                {agents.map((agent) => (
                  <option key={agent.id} value={agent.id}>
                    {agent.name}
                  </option>
                ))}
              </select>
            </div>

            {error && (
              <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg">
                <p className="text-sm text-red-700 flex items-center gap-2">
                  <AlertCircle size={16} />
                  {error}
                </p>
              </div>
            )}

            <div className="flex gap-3 justify-end">
              <button
                onClick={() => {
                  setShowAssignModal(false);
                  setError(null);
                  setSelectedAgent(conversation.assignedAgentId || 0);
                }}
                disabled={assigning}
                className="px-4 py-2 border border-gray-300 text-gray-700 rounded-lg hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed transition"
              >
                إلغاء
              </button>
              <button
                onClick={handleAssignConversation}
                disabled={assigning || !selectedAgent}
                className="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed transition"
              >
                {assigning ? 'جاري الإسناد...' : 'إسناد'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
