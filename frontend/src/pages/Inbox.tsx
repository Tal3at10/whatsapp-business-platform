import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { Search, User, Clock, MessageCircle } from 'lucide-react';
import { conversationApi } from '../services/api';
import { Chat } from './Chat';
import type { Conversation } from '../types';
import { formatDistance } from 'date-fns';
import { ar } from 'date-fns/locale';

export const Inbox = () => {
  const [conversations, setConversations] = useState<Conversation[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState('');
  const { conversationId } = useParams();
  const navigate = useNavigate();

  const selectedConversation = conversations.find(c => c.id === Number(conversationId));

  useEffect(() => {
    loadConversations();
  }, []);

  const loadConversations = async () => {
    try {
      setLoading(true);
      const data = await conversationApi.getAll();
      setConversations(data);
    } catch (err) {
      console.error('Error loading conversations:', err);
    } finally {
      setLoading(false);
    }
  };

  const filteredConversations = conversations.filter(c =>
    c.customerName.toLowerCase().includes(searchTerm.toLowerCase()) ||
    c.customerPhone.includes(searchTerm)
  );

  const getStatusColor = (status: number) => {
    switch (status) {
      case 1: return 'bg-yellow-100 text-yellow-800';
      case 2: return 'bg-blue-100 text-blue-800';
      case 3: return 'bg-green-100 text-green-800';
      case 4: return 'bg-gray-100 text-gray-800';
      default: return 'bg-gray-100 text-gray-800';
    }
  };

  const getStatusText = (status: number) => {
    switch (status) {
      case 1: return 'مفتوحة';
      case 2: return 'قيد المعالجة';
      case 3: return 'محلولة';
      case 4: return 'مغلقة';
      default: return 'غير معروف';
    }
  };

  const formatTimeAgo = (date?: string) => {
    if (!date) return '';
    return formatDistance(new Date(date), new Date(), { addSuffix: true, locale: ar });
  };

  return (
    <div className="flex h-[calc(100vh-8rem)] bg-white rounded-lg shadow-sm overflow-hidden">
      {/* Conversations List */}
      <div className={`${selectedConversation ? 'hidden md:flex' : 'flex'} flex-col w-full md:w-96 border-l`}>
        <div className="p-4 border-b bg-gray-50">
          <div className="relative">
            <Search className="absolute right-3 top-1/2 transform -translate-y-1/2 text-gray-400" size={20} />
            <input
              type="text"
              placeholder="البحث عن محادثة..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="w-full pr-10 pl-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-green-500 focus:border-transparent"
            />
          </div>
        </div>

        <div className="flex-1 overflow-y-auto">
          {loading ? (
            <div className="flex items-center justify-center h-32">
              <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-green-600"></div>
            </div>
          ) : filteredConversations.length === 0 ? (
            <div className="flex flex-col items-center justify-center h-32 text-gray-500">
              <MessageCircle size={48} className="mb-2 opacity-50" />
              <p>لا توجد محادثات</p>
            </div>
          ) : (
            <div className="divide-y">
              {filteredConversations.map((conversation) => (
                <button
                  key={conversation.id}
                  onClick={() => navigate(`/inbox/${conversation.id}`)}
                  className={`w-full p-4 text-right hover:bg-gray-50 transition ${
                    conversation.id === Number(conversationId) ? 'bg-green-50' : ''
                  }`}
                >
                  <div className="flex items-start justify-between mb-2">
                    <div className="flex items-center gap-2">
                      <div className="bg-green-100 p-2 rounded-full">
                        <User size={20} className="text-green-700" />
                      </div>
                      <div>
                        <h3 className="font-semibold text-gray-900">{conversation.customerName}</h3>
                        <p className="text-xs text-gray-500">{conversation.customerPhone}</p>
                      </div>
                    </div>
                  </div>

                  <p className="text-sm text-gray-600 truncate mb-2">
                    {conversation.messages && conversation.messages.length > 0
                      ? conversation.messages[conversation.messages.length - 1].content
                      : 'لا توجد رسائل'}
                  </p>

                  <div className="flex items-center justify-between">
                    <span className={`text-xs px-2 py-1 rounded-full ${getStatusColor(conversation.status)}`}>
                      {getStatusText(conversation.status)}
                    </span>
                    <div className="flex items-center gap-1 text-xs text-gray-500">
                      <Clock size={12} />
                      <span>{formatTimeAgo(conversation.lastMessageAt)}</span>
                    </div>
                  </div>

                  {conversation.assignedAgentName && (
                    <p className="text-xs text-gray-500 mt-2">
                      الموظف: {conversation.assignedAgentName}
                    </p>
                  )}
                </button>
              ))}
            </div>
          )}
        </div>
      </div>

      {/* Chat Area */}
      <div className={`${selectedConversation ? 'flex' : 'hidden md:flex'} flex-1`}>
        {selectedConversation ? (
          <Chat conversation={selectedConversation} onUpdate={loadConversations} />
        ) : (
          <div className="flex flex-col items-center justify-center h-full text-gray-500">
            <MessageCircle size={64} className="mb-4 opacity-50" />
            <p className="text-lg">اختر محادثة للبدء</p>
          </div>
        )}
      </div>
    </div>
  );
};
