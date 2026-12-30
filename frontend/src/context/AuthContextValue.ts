import { createContext } from 'react';
import type { UserRole } from '../types';

export interface AuthUser {
	userId: number;
	fullName: string;
	email: string;
	role: UserRole;
}

export interface AuthContextType {
	user: AuthUser | null;
	token: string | null;
	login: (email: string, password: string) => Promise<void>;
	register: (fullName: string, email: string, password: string) => Promise<void>;
	logout: () => void;
}

export const AuthContext = createContext<AuthContextType | undefined>(undefined);