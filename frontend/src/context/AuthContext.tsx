import { useCallback, useEffect, useState, type ReactNode } from 'react';
import { apiClient, setUnauthorizedHandler } from '../api/client';
import type { AuthResponse } from '../types';
import { AuthContext, type AuthUser } from './AuthContextValue';

function readInitialUser(): AuthUser | null {
    const savedUser = localStorage.getItem('hirepulse_user');
    if (!savedUser) return null;
    try {
        return JSON.parse(savedUser) as AuthUser;
    } catch {
        return null;
    }
}

export function AuthProvider({ children }: { children: ReactNode }) {
    const [token, setToken] = useState<string | null>(() =>
        localStorage.getItem('hirepulse_token')
    );
    const [user, setUser] = useState<AuthUser | null>(readInitialUser);

    const logout = useCallback(() => {
        localStorage.removeItem('hirepulse_token');
        localStorage.removeItem('hirepulse_user');
        setToken(null);
        setUser(null);
    }, []);

    useEffect(() => {
        setUnauthorizedHandler(() => {
            logout();
            if (window.location.pathname !== '/login') {
                window.location.href = '/login';
            }
        });
    }, [logout]);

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

    return (
        <AuthContext.Provider value={{ user, token, login, register, logout }}>
            {children}
        </AuthContext.Provider>
    );
}