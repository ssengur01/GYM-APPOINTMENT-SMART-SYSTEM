import React, { createContext, useContext, useState, useEffect } from 'react';
import type { ReactNode } from 'react';
import apiClient from '../config/api';

export const UserRole = {
  SuperAdmin: 0,
  StudioAdmin: 1,
  Trainer: 2,
  Customer: 3
} as const;

export type UserRole = typeof UserRole[keyof typeof UserRole];

// String mapping for display
export const UserRoleString: Record<number, string> = {
  [UserRole.SuperAdmin]: 'SuperAdmin',
  [UserRole.StudioAdmin]: 'StudioAdmin',
  [UserRole.Trainer]: 'Trainer',
  [UserRole.Customer]: 'Customer'
};

export interface User {
  id: number;
  email: string;
  role: number;
  tenantId?: number;
  tenantName?: string;
}

interface AuthContextType {
  user: User | null;
  token: string | null;
  login: (email: string, password: string) => Promise<void>;
  logout: () => void;
  isAuthenticated: boolean;
  isLoading: boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

interface AuthProviderProps {
  children: ReactNode;
}

export const AuthProvider: React.FC<AuthProviderProps> = ({ children }) => {
  const [user, setUser] = useState<User | null>(null);
  const [token, setToken] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    // Check for existing token on mount
    const storedToken = localStorage.getItem('authToken');
    const storedUser = localStorage.getItem('user');

    if (storedToken && storedUser) {
      setToken(storedToken);
      setUser(JSON.parse(storedUser));
    }
    setIsLoading(false);
  }, []);

  const login = async (email: string, password: string) => {
    try {
      const response = await apiClient.post('/auth/login', { email, password });
      const { token: authToken, user: userData } = response.data;

      // Convert role string to enum
      let roleEnum: UserRole;
      switch (userData.role) {
        case 'SuperAdmin':
          roleEnum = UserRole.SuperAdmin;
          break;
        case 'StudioAdmin':
          roleEnum = UserRole.StudioAdmin;
          break;
        case 'Trainer':
          roleEnum = UserRole.Trainer;
          break;
        case 'Customer':
          roleEnum = UserRole.Customer;
          break;
        default:
          roleEnum = UserRole.Customer;
      }

      const user: User = {
        ...userData,
        role: roleEnum
      };

      setToken(authToken);
      setUser(user);

      localStorage.setItem('authToken', authToken);
      localStorage.setItem('user', JSON.stringify(user));
    } catch (error) {
      console.error('Login error:', error);
      throw error;
    }
  };

  const logout = () => {
    setToken(null);
    setUser(null);
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
  };

  const value: AuthContextType = {
    user,
    token,
    login,
    logout,
    isAuthenticated: !!token,
    isLoading,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};
