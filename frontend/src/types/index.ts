export type UserRole = 'Admin' | 'Recruiter' | 'HiringManager' | 'Candidate';

export type ApplicationStatus =
	| 'Applied'
	| 'Screening'
	| 'Interview'
	| 'Offer'
	| 'Withdrawn'
	| 'Rejected';

export interface AuthResponse {
	userId: number;
	fullName: string;
	email: string;
	role: UserRole;
	token: string;
	expiresAtUtc: string;
}

export interface UserProfile {
	userId: string;
	fullName: string;
	email: string;
	role: UserRole;
}

export interface JobPosting {
	id: number;
	title: string;
	department: string;
	location?: string;
	description: string;
	isPublished: boolean;
	requiredSkills: string[];
	createdAtUtc: string;
}

export interface CandidateApplication {
	id: number;
	jobPostingId: number;
	jobTitle: string;
	department: string;
	resumeUrl: string;
	status: ApplicationStatus;
	coverNote?: string;
	createdAtUtc: string;
}