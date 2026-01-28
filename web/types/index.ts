export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  role: UserRole;
  tenantId: string;
}

export enum UserRole {
  SuperAdmin = 'SuperAdmin',
  TenantAdmin = 'TenantAdmin',
  TenantManager = 'TenantManager',
  TenantUser = 'TenantUser',
  Public = 'Public',
}

export interface AuthResponse {
  token: string;
  email: string;
  fullName: string;
  role: string;
  tenantSlug: string;
  expiresAt: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  tenantName: string;
}

export interface Tenant {
  id: string;
  name: string;
  slug: string;
  logoUrl?: string;
  isActive: boolean;
  contactEmail?: string;
  contactPhone?: string;
  address?: string;
}

export interface Venue {
  id: string;
  tenantId: string;
  name: string;
  description?: string;
  address?: string;
  city?: string;
  country?: string;
  isActive: boolean;
}

export interface Room {
  id: string;
  tenantId: string;
  venueId: string;
  name: string;
  description?: string;
  capacity?: number;
  layoutImageUrl?: string;
  isActive: boolean;
}

export interface Seat {
  id: string;
  tenantId: string;
  roomId: string;
  publicId: string;
  name: string;
  qrCodeValue: string;
  status: SeatStatus;
  coordinates?: {
    x: number;
    y: number;
    width: number;
    height: number;
  };
}

export enum SeatStatus {
  Active = 'Active',
  Inactive = 'Inactive',
  Maintenance = 'Maintenance',
  Reserved = 'Reserved',
}

export interface ApiError {
  message: string;
  errors?: Record<string, string[]>;
}

// DTO Types for API requests
export interface CreateVenueDto {
  name: string;
  description?: string;
  address?: string;
  city?: string;
  country?: string;
}

export interface UpdateVenueDto {
  name?: string;
  description?: string;
  address?: string;
  city?: string;
  country?: string;
  isActive?: boolean;
}

export interface CreateRoomDto {
  venueId: string;
  name: string;
  description?: string;
  capacity?: number;
}

export interface UpdateRoomDto {
  venueId?: string;
  name?: string;
  description?: string;
  capacity?: number;
  layoutImageUrl?: string;
  isActive?: boolean;
}

export interface CreateSeatDto {
  roomId: string;
  name: string;
  coordinates?: {
    x: number;
    y: number;
    width: number;
    height: number;
  };
}

export interface UpdateSeatDto {
  roomId?: string;
  name?: string;
  status?: SeatStatus;
  coordinates?: {
    x: number;
    y: number;
    width: number;
    height: number;
  };
}
