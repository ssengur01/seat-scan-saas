import { apiClient } from './client';
import type { Room, CreateRoomDto, UpdateRoomDto } from '@/types';

export const roomsApi = {
  getAll: async (): Promise<Room[]> => {
    const response = await apiClient.get('/rooms');
    return response.data;
  },

  getById: async (id: string): Promise<Room> => {
    const response = await apiClient.get(`/rooms/${id}`);
    return response.data;
  },

  getByVenue: async (venueId: string): Promise<Room[]> => {
    const response = await apiClient.get(`/rooms?venueId=${venueId}`);
    return response.data;
  },

  create: async (data: CreateRoomDto): Promise<Room> => {
    const response = await apiClient.post('/rooms', data);
    return response.data;
  },

  update: async (id: string, data: UpdateRoomDto): Promise<Room> => {
    const response = await apiClient.put(`/rooms/${id}`, data);
    return response.data;
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/rooms/${id}`);
  },
};
