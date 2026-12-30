import { Link, useNavigate } from 'react-router-dom';
import { Activity, LogOut } from 'lucide-react';
import { useAuth } from '../context/AuthContext';

export function Navbar() {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/');
    };

    return (
        <header className="sticky top-0 z-40 border-b border-slate-200/80 bg-white/90 backdrop-blur">
            <div className="mx-auto flex h-16 max-w-6xl items-center justify-between px-6">
                <Link to="/" className="flex items-center gap-2.5">
                    <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-indigo-600 text-white shadow-sm">
                        <Activity className="h-4.5 w-4.5" strokeWidth={2.5} />
                    </div>
                    <span className="text-lg font-bold tracking-tight text-slate-900">
                        HirePulse
                    </span>
                </Link>

                <nav className="flex items-center gap-6">
                    <Link
                        to="/jobs"
                        className="text-sm font-medium text-slate-600 transition hover:text-indigo-600"
                    >
                        Roles
                    </Link>

                    {user ? (
                        <div className="flex items-center gap-4">
                            <Link
                                to="/dashboard"
                                className="text-sm font-medium text-slate-600 transition hover:text-indigo-600"
                            >
                                My workspace
                            </Link>
                            <span className="rounded-full bg-indigo-50 px-2.5 py-1 text-xs font-semibold text-indigo-700">
                                {user.role}
                            </span>
                            <button
                                onClick={handleLogout}
                                className="inline-flex items-center gap-1.5 rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-700 transition hover:bg-slate-50"
                            >
                                <LogOut className="h-3.5 w-3.5" />
                                Sign out
                            </button>
                        </div>
                    ) : (
                        <div className="flex items-center gap-3">
                            <Link
                                to="/login"
                                className="text-sm font-medium text-slate-700 transition hover:text-indigo-600"
                            >
                                Sign in
                            </Link>
                            <Link
                                to="/register"
                                className="rounded-lg bg-indigo-600 px-4 py-2 text-sm font-semibold text-white shadow-sm transition hover:bg-indigo-700"
                            >
                                Get started
                            </Link>
                        </div>
                    )}
                </nav>
            </div>
        </header>
    );
}