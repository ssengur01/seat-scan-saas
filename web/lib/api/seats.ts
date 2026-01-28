import { apiClient } from './client';
import type { Seat, CreateSeatDto, UpdateSeatDto } from '@/types';

export const seatsApi = {
  getAll: async (): Promise<Seat[]> => {
    const response = await apiClient.get('/seats');
    return response.data;
  },

  getById: async (id: string): Promise<Seat> => {
    const response = await apiClient.get(`/seats/${id}`);
    return response.data;
  },

  getByRoom: async (roomId: string): Promise<Seat[]> => {
    const response = await apiClient.get(`/seats?roomId=${roomId}`);
    return response.data;
  },

  create: async (data: CreateSeatDto): Promise<Seat> => {
    const response = await apiClient.post('/seats', data);
    return response.data;
  },

  update: async (id: string, data: UpdateSeatDto): Promise<Seat> => {
    const response = await apiClient.put(`/seats/${id}`, data);
    return response.data;
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/seats/${id}`);
  },

  generateQR: async (id: string): Promise<{ qrCodeDataUrl: string }> => {
    const response = await apiClient.get(`/seats/${id}/qr`);
    return response.data;
  },
};
