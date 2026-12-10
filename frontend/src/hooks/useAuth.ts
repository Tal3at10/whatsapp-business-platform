import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { authApi } from '../services/api';
import { getUser, setUser, setToken, removeToken, removeUser } from '../utils/auth';
import type { User, LoginRequest } from '../types';

export const useAuth = () => {
  const [user, setCurrentUser] = useState<User | null>(getUser());
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const navigate = useNavigate();

  useEffect(() => {
    const storedUser = getUser();
    setCurrentUser(storedUser);
  }, []);

  const login = async (credentials: LoginRequest) => {
    try {
      setLoading(true);
      setError(null);
      const response = await authApi.login(credentials);
      setToken(response.token);
      setUser(response.user);
      setCurrentUser(response.user);
      navigate('/');
    } catch (err: any) {
      setError(err.response?.data?.message || 'بيانات الدخول غير صحيحة');
      throw err;
    } finally {
      setLoading(false);
    }
  };

  const logout = () => {
    removeToken();
    removeUser();
    setCurrentUser(null);
    navigate('/login');
  };

  return { user, login, logout, loading, error };
};
