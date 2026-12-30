import { createContext, useContext, useState, useEffect, type ReactNode } from 'react';
import { apiClient } from '../api/client';
import type { AuthResponse, UserRole } from '../types';

interface AuthUser {
    userId: number;
    fullName: string;
    email: string;
    role: UserRole;
}

interface AuthContextType {
    user: AuthUser | null;
    token: string | null;
    isLoading: boolean;
    login: (email: string, password: string) => Promise<void>;
    register: (fullName: string, email: string, password: string) => Promise<void>;
    logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [user, setUser] = useState<AuthUser | null>(null);
    const [token, setToken] = useState<string | null>(null);
    const [isLoading, setIsLoading] = useState(true);

    useEffect(() => {
        const savedToken = localStorage.getItem('hirepulse_token');
        const savedUser = localStorage.getItem('hirepulse_user');
        if (savedToken && savedUser) {
            setToken(savedToken);
            setUser(JSON.parse(savedUser));
        }
        setIsLoading(false);
    }, []);

    const persistAuth = (data: AuthResponse) => {
        const authUser: AuthUser = {
            userId: data.userId,
            fullName: data.fullName,
            email: data.email,
            role: data.role,
        };
        localStorage.setItem('hirepulse_token', data.token);
        localStorage.setItem('hirepulse_user', JSON.stringify(authUser));
        setToken(data.token);
        setUser(authUser);
    };

    const login = async (email: string, password: string) => {
        const { data } = await apiClient.post<AuthResponse>('/Auth/login', { email, password });
        persistAuth(data);
    };

    const register = async (fullName: string, email: string, password: string) => {
        const { data } = await apiClient.post<AuthResponse>('/Auth/register', {
            fullName,
            email,
            password,
        });
        persistAuth(data);
    };

    const logout = () => {
        localStorage.removeItem('hirepulse_token');
        localStorage.removeItem('hirepulse_user');
        setToken(null);
        setUser(null);
    };

    return (
        <AuthContext.Provider value={{ user, token, isLoading, login, register, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const ctx = useContext(AuthContext);
    if (!ctx) throw new Error('useAuth must be used inside AuthProvider');
    return ctx;
}