'use client';

import { ProtectedRoute } from '@/components/layout/ProtectedRoute';
import { DashboardLayout } from '@/components/layout/DashboardLayout';
import { Box, Paper, Typography, CircularProgress } from '@mui/material';
import {
  Business as BusinessIcon,
  MeetingRoom as RoomIcon,
  EventSeat as SeatIcon,
  QrCode as QrCodeIcon,
} from '@mui/icons-material';
import { useQuery } from '@tanstack/react-query';
import { venuesApi } from '@/lib/api/venues';
import { roomsApi } from '@/lib/api/rooms';
import { seatsApi } from '@/lib/api/seats';

interface StatCardProps {
  title: string;
  value: number;
  icon: React.ReactNode;
  color: string;
  isLoading?: boolean;
}

function StatCard({ title, value, icon, color, isLoading }: StatCardProps) {
  return (
    <Paper
      sx={{
        p: 3,
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'space-between',
      }}
    >
      <Box>
        <Typography variant="h6" color="text.secondary">
          {title}
        </Typography>
        {isLoading ? (
          <CircularProgress size={24} sx={{ mt: 1 }} />
        ) : (
          <Typography variant="h3">{value}</Typography>
        )}
      </Box>
      <Box
        sx={{
          backgroundColor: color,
          borderRadius: 2,
          p: 2,
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
        }}
      >
        {icon}
      </Box>
    </Paper>
  );
}

export default function DashboardPage() {
  const { data: venues = [], isLoading: venuesLoading } = useQuery({
    queryKey: ['venues'],
    queryFn: venuesApi.getAll,
  });

  const { data: rooms = [], isLoading: roomsLoading } = useQuery({
    queryKey: ['rooms'],
    queryFn: roomsApi.getAll,
  });

  const { data: seats = [], isLoading: seatsLoading } = useQuery({
    queryKey: ['seats'],
    queryFn: seatsApi.getAll,
  });

  const activeSeats = seats.filter((seat) => seat.status === 'Active');

  return (
    <ProtectedRoute>
      <DashboardLayout>
        <Box>
          <Typography variant="h4" gutterBottom>
            Dashboard Overview
          </Typography>
          <Box
            sx={{
              display: 'grid',
              gridTemplateColumns: {
                xs: '1fr',
                sm: 'repeat(2, 1fr)',
                md: 'repeat(4, 1fr)',
              },
              gap: 3,
              mt: 2,
            }}
          >
            <StatCard
              title="Total Venues"
              value={venues.length}
              icon={<BusinessIcon sx={{ color: 'white', fontSize: 40 }} />}
              color="#1976d2"
              isLoading={venuesLoading}
            />
            <StatCard
              title="Total Rooms"
              value={rooms.length}
              icon={<RoomIcon sx={{ color: 'white', fontSize: 40 }} />}
              color="#2e7d32"
              isLoading={roomsLoading}
            />
            <StatCard
              title="Total Seats"
              value={seats.length}
              icon={<SeatIcon sx={{ color: 'white', fontSize: 40 }} />}
              color="#ed6c02"
              isLoading={seatsLoading}
            />
            <StatCard
              title="Active Seats"
              value={activeSeats.length}
              icon={<QrCodeIcon sx={{ color: 'white', fontSize: 40 }} />}
              color="#9c27b0"
              isLoading={seatsLoading}
            />
          </Box>

          <Paper sx={{ mt: 4, p: 3 }}>
            <Typography variant="h6" gutterBottom>
              Welcome to SeatScan Admin!
            </Typography>
            <Typography variant="body1" color="text.secondary">
              Manage your venues, rooms, and seats from this dashboard. Use the sidebar navigation
              to access different management pages.
            </Typography>
          </Paper>
        </Box>
      </DashboardLayout>
    </ProtectedRoute>
  );
}
