import { apiClient } from './client';
import type { Venue, CreateVenueDto, UpdateVenueDto } from '@/types';

export const venuesApi = {
  getAll: async (): Promise<Venue[]> => {
    const response = await apiClient.get('/venues');
    return response.data;
  },

  getById: async (id: string): Promise<Venue> => {
    const response = await apiClient.get(`/venues/${id}`);
    return response.data;
  },

  create: async (data: CreateVenueDto): Promise<Venue> => {
    const response = await apiClient.post('/venues', data);
    return response.data;
  },

  update: async (id: string, data: UpdateVenueDto): Promise<Venue> => {
    const response = await apiClient.put(`/venues/${id}`, data);
    return response.data;
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/venues/${id}`);
  },
};
