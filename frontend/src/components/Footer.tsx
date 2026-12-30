import { Link } from 'react-router-dom';
import { Activity, ArrowUpRight } from 'lucide-react';

export function Footer() {
    return (
        <footer className="border-t border-slate-200 bg-white">
            <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-5">
                <div className="flex items-center gap-2">
                    <div className="flex h-7 w-7 items-center justify-center rounded-lg bg-indigo-600 text-white">
                        <Activity className="h-4 w-4" strokeWidth={2.5} />
                    </div>
                    <span className="text-sm font-bold text-slate-900">HirePulse</span>
                </div>

                <Link
                    to="/login"
                    className="inline-flex items-center gap-1 text-sm font-medium text-indigo-600 transition hover:text-indigo-700"
                >
                    Staff sign in
                    <ArrowUpRight className="h-3.5 w-3.5" />
                </Link>
            </div>
        </footer>
    );
}