import { useState, useEffect } from 'react';
import { MessageCircle, MessageSquare, TrendingUp, Users, Clock } from 'lucide-react';
import { dashboardApi } from '../services/api';
import type { DashboardStats } from '../types';

export const Dashboard = () => {
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      setLoading(true);
      const data = await dashboardApi.getStats();
      setStats(data);
    } catch (err) {
      console.error('Error loading stats:', err);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-green-600"></div>
      </div>
    );
  }

  if (!stats) {
    return (
      <div className="text-center text-gray-500 py-12">
        <p>فشل في تحميل الإحصائيات</p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-3xl font-bold text-gray-900">لوحة التحكم</h1>
        <p className="text-gray-600 mt-2">إحصائيات المحادثات والرسائل</p>
      </div>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <div className="bg-white rounded-lg shadow-sm p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 font-medium">إجمالي المحادثات</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.totalConversations}</p>
            </div>
            <div className="bg-blue-100 p-3 rounded-lg">
              <MessageCircle className="text-blue-600" size={24} />
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow-sm p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 font-medium">محادثات مفتوحة</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.openConversations}</p>
            </div>
            <div className="bg-yellow-100 p-3 rounded-lg">
              <MessageSquare className="text-yellow-600" size={24} />
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow-sm p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 font-medium">محادثات مغلقة</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.closedConversations}</p>
            </div>
            <div className="bg-gray-100 p-3 rounded-lg">
              <MessageCircle className="text-gray-600" size={24} />
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow-sm p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-600 font-medium">الرسائل الواردة</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.totalIncomingMessages}</p>
            </div>
            <div className="bg-green-100 p-3 rounded-lg">
              <TrendingUp className="text-green-600" size={24} />
            </div>
          </div>
        </div>
      </div>

      {/* Additional Stats */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="bg-white rounded-lg shadow-sm p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4 flex items-center gap-2">
            <MessageSquare size={20} />
            الرسائل الصادرة
          </h2>
          <p className="text-4xl font-bold text-gray-900">{stats.totalOutgoingMessages}</p>
        </div>

        {/* Agent Stats */}
        <div className="bg-white rounded-lg shadow-sm p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4 flex items-center gap-2">
            <Users size={20} />
            إحصائيات الموظفين
          </h2>
          <div className="space-y-3">
            {stats.agentStats.map((agent) => (
              <div key={agent.agentId} className="flex items-center justify-between py-2 border-b last:border-b-0">
                <div>
                  <p className="font-medium text-gray-900">{agent.agentName}</p>
                  {agent.averageFirstResponseTime && (
                    <div className="flex items-center gap-1 text-xs text-gray-500 mt-1">
                      <Clock size={12} />
                      <span>متوسط وقت الرد: {agent.averageFirstResponseTime.toFixed(1)} دقيقة</span>
                    </div>
                  )}
                </div>
                <span className="bg-green-100 text-green-800 text-sm font-semibold px-3 py-1 rounded-full">
                  {agent.conversationCount} محادثة
                </span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
};
