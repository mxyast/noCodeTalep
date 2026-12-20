import { UserRole } from './user-role.type';

export interface AuthUser {
    id: string;
    fullName: string;
    email: string;
    role: UserRole;
}