import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
    AlertCircle,
    ArrowRight,
    ArrowUpRight,
    Briefcase,
    Check,
    MapPin,
    RefreshCw,
} from 'lucide-react';
import { apiClient } from '../api/client';
import { useAuth } from '../context/useAuth';
import type { JobPosting } from '../types';

export function LandingPage() {
    const { user } = useAuth();
    const [jobs, setJobs] = useState<JobPosting[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(false);

    const loadJobs = useCallback(async () => {
        setLoading(true);
        setError(false);
        try {
            const res = await apiClient.get<JobPosting[]>('/Jobs');
            setJobs(res.data.slice(0, 3));
        } catch {
            setError(true);
            setJobs([]);
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        loadJobs();
    }, [loadJobs]);

    const featured = jobs[0];

    return (
        <main className="bg-slate-50/60">
            {/* Hero Section */}
            <section className="mx-auto max-w-6xl px-6 pb-16 pt-14 lg:pt-20">
                <div className="grid items-center gap-12 lg:grid-cols-12">
                    {/* Left Copy */}
                    <div className="lg:col-span-6">
                        <div className="mb-6 inline-flex items-center gap-2 rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold tracking-wide text-indigo-700">
                            <span className="h-1.5 w-1.5 rounded-full bg-indigo-600" />
                            HIREPULSE CAREERS
                        </div>

                        <h1 className="text-5xl font-extrabold leading-[1.08] tracking-tight text-slate-900 sm:text-6xl">
                            Good work
                            <br />
                            starts <span className="text-indigo-600">here.</span>
                        </h1>

                        <p className="mt-6 max-w-lg text-base leading-relaxed text-slate-600">
                            Find a role that fits. Keep your applications and interview details
                            in one place, from the first step to the offer.
                        </p>

                        <div className="mt-8 flex flex-wrap items-center gap-3">
                            <Link
                                to="/jobs"
                                className="inline-flex items-center gap-2 rounded-xl bg-indigo-600 px-5 py-3 text-sm font-semibold text-white shadow-sm transition hover:bg-indigo-700"
                            >
                                Explore roles
                                <ArrowRight className="h-4 w-4" />
                            </Link>
                            <Link
                                to={user ? '/dashboard' : '/login'}
                                className="inline-flex items-center rounded-xl border border-slate-200 bg-white px-5 py-3 text-sm font-semibold text-slate-800 shadow-xs transition hover:bg-slate-50"
                            >
                                My workspace
                            </Link>
                        </div>
                    </div>

                    {/* Right Visual Board */}
                    <div className="relative lg:col-span-6">
                        <div className="relative rounded-3xl border border-indigo-100 bg-gradient-to-br from-indigo-50 via-white to-violet-50 p-6 shadow-sm sm:p-8">
                            <div className="mb-5 inline-flex items-center gap-2 rounded-full bg-white px-3 py-1 text-[11px] font-semibold tracking-wide text-indigo-700 shadow-xs">
                                <span className="h-1.5 w-1.5 rounded-full bg-indigo-500" />
                                THE OPPORTUNITY BOARD
                            </div>

                            <div className="relative rounded-2xl border border-slate-200/80 bg-white p-6 shadow-md">
                                {featured ? (
                                    <>
                                        <div className="flex items-start justify-between">
                                            <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-indigo-600 text-white shadow-sm">
                                                <Briefcase className="h-5 w-5" />
                                            </div>
                                            <span className="rounded-full bg-indigo-50 px-2.5 py-1 text-xs font-medium text-indigo-700">
                                                Featured role
                                            </span>
                                        </div>

                                        <p className="mt-5 text-xs font-medium text-slate-500">
                                            {featured.department}
                                        </p>
                                        <h2 className="mt-1 text-xl font-bold text-slate-900">
                                            {featured.title}
                                        </h2>

                                        <div className="mt-2 flex items-center gap-2 text-xs text-slate-500">
                                            <MapPin className="h-3.5 w-3.5" />
                                            <span>{featured.location || 'Remote · Full-time'}</span>
                                        </div>

                                        <div className="mt-5 flex items-center justify-between border-t border-slate-100 pt-4">
                                            <span className="text-xs font-medium text-indigo-600">
                                                {featured.requiredSkills?.[0] || 'Open now'}
                                            </span>
                                            <Link
                                                to="/jobs"
                                                className="text-indigo-600 transition hover:translate-x-0.5 hover:text-indigo-700"
                                                aria-label="View role"
                                            >
                                                <ArrowUpRight className="h-4 w-4" />
                                            </Link>
                                        </div>
                                    </>
                                ) : (
                                    <div className="py-6 text-center text-sm text-slate-500">
                                        {loading
                                            ? 'Loading featured role...'
                                            : error
                                                ? "Couldn't load featured role."
                                                : 'No open roles yet.'}
                                    </div>
                                )}
                            </div>

                            <div className="mt-4 flex justify-end">
                                <div className="inline-flex items-center gap-2 rounded-xl border border-emerald-100 bg-white px-4 py-2.5 text-xs font-semibold text-slate-800 shadow-md">
                                    <span className="flex h-5 w-5 items-center justify-center rounded-full bg-emerald-50 text-emerald-600">
                                        <Check className="h-3 w-3" strokeWidth={3} />
                                    </span>
                                    Application received
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>

            {/* Featured Opportunities */}
            <section className="mx-auto max-w-6xl px-6 pb-20 pt-4">
                <div className="mb-6 flex items-end justify-between">
                    <div>
                        <h2 className="text-2xl font-bold tracking-tight text-slate-900">
                            Featured opportunities
                        </h2>
                        <p className="mt-1 text-sm text-slate-500">
                            Live open roles from HirePulse.
                        </p>
                    </div>
                    {!loading && !error && (
                        <span className="rounded-full bg-slate-100 px-3 py-1 text-xs font-medium text-slate-600">
                            {jobs.length} {jobs.length === 1 ? 'open role' : 'open roles'}
                        </span>
                    )}
                </div>

                {loading ? (
                    <div className="rounded-2xl border border-slate-200 bg-white p-10 text-center text-sm text-slate-500">
                        Loading roles...
                    </div>
                ) : error ? (
                    <div className="flex flex-col items-center justify-center gap-3 rounded-2xl border border-red-200 bg-red-50/60 p-10 text-center">
                        <AlertCircle className="h-6 w-6 text-red-600" />
                        <p className="text-sm font-semibold text-slate-900">
                            Couldn't load roles
                        </p>
                        <p className="text-xs text-slate-600">
                            Make sure the HirePulse API is running and try again.
                        </p>
                        <button
                            type="button"
                            onClick={loadJobs}
                            className="mt-1 inline-flex items-center gap-1.5 rounded-lg bg-white px-4 py-2 text-xs font-semibold text-slate-800 shadow-xs ring-1 ring-slate-200 transition hover:bg-slate-50"
                        >
                            <RefreshCw className="h-3.5 w-3.5" />
                            Retry
                        </button>
                    </div>
                ) : jobs.length === 0 ? (
                    <div className="rounded-2xl border border-dashed border-slate-300 bg-white p-10 text-center">
                        <p className="text-sm font-semibold text-slate-900">
                            No open roles yet
                        </p>
                        <p className="mt-1 text-xs text-slate-500">
                            Check back soon for new opportunities.
                        </p>
                    </div>
                ) : (
                    <div className="grid gap-5 md:grid-cols-3">
                        {jobs.map((job) => (
                            <Link
                                key={job.id}
                                to="/jobs"
                                className="group rounded-2xl border border-slate-200 bg-white p-5 shadow-xs transition hover:border-indigo-200 hover:shadow-md"
                            >
                                <div className="mb-4 flex items-center gap-2.5">
                                    <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-indigo-50 text-indigo-600 transition group-hover:bg-indigo-600 group-hover:text-white">
                                        <Briefcase className="h-4 w-4" />
                                    </div>
                                    <span className="text-xs font-medium text-slate-500">
                                        {job.department}
                                    </span>
                                </div>

                                <h3 className="text-base font-bold text-slate-900 transition group-hover:text-indigo-600">
                                    {job.title}
                                </h3>

                                <p className="mt-1.5 flex items-center gap-1.5 text-xs text-slate-500">
                                    <MapPin className="h-3.5 w-3.5" />
                                    {job.location || 'Remote · Full-time'}
                                </p>
                            </Link>
                        ))}
                    </div>
                )}
            </section>
        </main>
    );
}