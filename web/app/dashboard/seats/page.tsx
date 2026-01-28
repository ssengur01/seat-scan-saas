'use client';

import { useState } from 'react';
import { ProtectedRoute } from '@/components/layout/ProtectedRoute';
import { DashboardLayout } from '@/components/layout/DashboardLayout';
import {
  Box,
  Button,
  Paper,
  Typography,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Chip,
  MenuItem,
} from '@mui/material';
import {
  Add as AddIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  QrCode as QrCodeIcon,
} from '@mui/icons-material';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { QRCodeCanvas } from 'qrcode.react';
import { seatsApi } from '@/lib/api/seats';
import { roomsApi } from '@/lib/api/rooms';
import { venuesApi } from '@/lib/api/venues';
import type { Seat, CreateSeatDto, UpdateSeatDto, SeatStatus } from '@/types';

const seatSchema = z.object({
  roomId: z.string().min(1, 'Room is required'),
  name: z.string().min(1, 'Name is required'),
});

type SeatFormData = z.infer<typeof seatSchema>;

export default function SeatsPage() {
  const [openDialog, setOpenDialog] = useState(false);
  const [openQRDialog, setOpenQRDialog] = useState(false);
  const [editingSeat, setEditingSeat] = useState<Seat | null>(null);
  const [selectedSeat, setSelectedSeat] = useState<Seat | null>(null);
  const queryClient = useQueryClient();

  const { data: seats = [], isLoading } = useQuery({
    queryKey: ['seats'],
    queryFn: seatsApi.getAll,
  });

  const { data: rooms = [] } = useQuery({
    queryKey: ['rooms'],
    queryFn: roomsApi.getAll,
  });

  const { data: venues = [] } = useQuery({
    queryKey: ['venues'],
    queryFn: venuesApi.getAll,
  });

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<SeatFormData>({
    resolver: zodResolver(seatSchema),
  });

  const createMutation = useMutation({
    mutationFn: (data: CreateSeatDto) => seatsApi.create(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['seats'] });
      handleCloseDialog();
    },
  });

  const updateMutation = useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateSeatDto }) =>
      seatsApi.update(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['seats'] });
      handleCloseDialog();
    },
  });

  const deleteMutation = useMutation({
    mutationFn: (id: string) => seatsApi.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['seats'] });
    },
  });

  const handleOpenDialog = (seat?: Seat) => {
    if (seat) {
      setEditingSeat(seat);
      reset({
        roomId: seat.roomId,
        name: seat.name,
      });
    } else {
      setEditingSeat(null);
      reset({
        roomId: '',
        name: '',
      });
    }
    setOpenDialog(true);
  };

  const handleCloseDialog = () => {
    setOpenDialog(false);
    setEditingSeat(null);
    reset();
  };

  const handleOpenQRDialog = (seat: Seat) => {
    setSelectedSeat(seat);
    setOpenQRDialog(true);
  };

  const handleCloseQRDialog = () => {
    setOpenQRDialog(false);
    setSelectedSeat(null);
  };

  const onSubmit = (data: SeatFormData) => {
    if (editingSeat) {
      updateMutation.mutate({ id: editingSeat.id, data });
    } else {
      createMutation.mutate(data);
    }
  };

  const handleDelete = (id: string) => {
    if (confirm('Are you sure you want to delete this seat?')) {
      deleteMutation.mutate(id);
    }
  };

  const getRoomName = (roomId: string) => {
    const room = rooms.find((r) => r.id === roomId);
    return room?.name || 'Unknown';
  };

  const getVenueName = (roomId: string) => {
    const room = rooms.find((r) => r.id === roomId);
    if (!room) return 'Unknown';
    const venue = venues.find((v) => v.id === room.venueId);
    return venue?.name || 'Unknown';
  };

  const getStatusColor = (status: SeatStatus): 'success' | 'default' | 'warning' | 'error' => {
    switch (status) {
      case 'Active':
        return 'success';
      case 'Inactive':
        return 'default';
      case 'Maintenance':
        return 'warning';
      case 'Reserved':
        return 'error';
      default:
        return 'default';
    }
  };

  const handleDownloadQR = () => {
    if (!selectedSeat) return;

    const canvas = document.querySelector('#qr-canvas') as HTMLCanvasElement;
    if (canvas) {
      const url = canvas.toDataURL('image/png');
      const link = document.createElement('a');
      link.download = `seat-${selectedSeat.publicId}.png`;
      link.href = url;
      link.click();
    }
  };

  return (
    <ProtectedRoute>
      <DashboardLayout>
        <Box>
          <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 3 }}>
            <Typography variant="h4">Seats</Typography>
            <Button
              variant="contained"
              startIcon={<AddIcon />}
              onClick={() => handleOpenDialog()}
            >
              Add Seat
            </Button>
          </Box>

          <TableContainer component={Paper}>
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell>Public ID</TableCell>
                  <TableCell>Name</TableCell>
                  <TableCell>Venue</TableCell>
                  <TableCell>Room</TableCell>
                  <TableCell>Status</TableCell>
                  <TableCell align="right">Actions</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {isLoading ? (
                  <TableRow>
                    <TableCell colSpan={6} align="center">
                      Loading...
                    </TableCell>
                  </TableRow>
                ) : seats.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={6} align="center">
                      No seats found
                    </TableCell>
                  </TableRow>
                ) : (
                  seats.map((seat) => (
                    <TableRow key={seat.id}>
                      <TableCell>
                        <Typography variant="body2" fontFamily="monospace">
                          {seat.publicId}
                        </Typography>
                      </TableCell>
                      <TableCell>{seat.name}</TableCell>
                      <TableCell>{getVenueName(seat.roomId)}</TableCell>
                      <TableCell>{getRoomName(seat.roomId)}</TableCell>
                      <TableCell>
                        <Chip
                          label={seat.status}
                          color={getStatusColor(seat.status)}
                          size="small"
                        />
                      </TableCell>
                      <TableCell align="right">
                        <IconButton
                          size="small"
                          onClick={() => handleOpenQRDialog(seat)}
                          title="View QR Code"
                        >
                          <QrCodeIcon />
                        </IconButton>
                        <IconButton
                          size="small"
                          onClick={() => handleOpenDialog(seat)}
                        >
                          <EditIcon />
                        </IconButton>
                        <IconButton
                          size="small"
                          onClick={() => handleDelete(seat.id)}
                        >
                          <DeleteIcon />
                        </IconButton>
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </TableContainer>

          <Dialog open={openDialog} onClose={handleCloseDialog} maxWidth="sm" fullWidth>
            <form onSubmit={handleSubmit(onSubmit)}>
              <DialogTitle>
                {editingSeat ? 'Edit Seat' : 'Add New Seat'}
              </DialogTitle>
              <DialogContent>
                <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
                  <TextField
                    select
                    label="Room"
                    fullWidth
                    {...register('roomId')}
                    error={!!errors.roomId}
                    helperText={errors.roomId?.message}
                    defaultValue=""
                  >
                    {rooms.map((room) => (
                      <MenuItem key={room.id} value={room.id}>
                        {room.name} ({getVenueName(room.id)})
                      </MenuItem>
                    ))}
                  </TextField>
                  <TextField
                    label="Name"
                    fullWidth
                    {...register('name')}
                    error={!!errors.name}
                    helperText={errors.name?.message}
                  />
                </Box>
              </DialogContent>
              <DialogActions>
                <Button onClick={handleCloseDialog}>Cancel</Button>
                <Button
                  type="submit"
                  variant="contained"
                  disabled={createMutation.isPending || updateMutation.isPending}
                >
                  {editingSeat ? 'Update' : 'Create'}
                </Button>
              </DialogActions>
            </form>
          </Dialog>

          <Dialog open={openQRDialog} onClose={handleCloseQRDialog} maxWidth="sm" fullWidth>
            <DialogTitle>QR Code - {selectedSeat?.name}</DialogTitle>
            <DialogContent>
              <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 2, py: 2 }}>
                {selectedSeat && (
                  <>
                    <Typography variant="body2" color="text.secondary">
                      Public ID: <strong>{selectedSeat.publicId}</strong>
                    </Typography>
                    <Paper sx={{ p: 2, bgcolor: 'white' }}>
                      <QRCodeCanvas
                        id="qr-canvas"
                        value={selectedSeat.qrCodeValue}
                        size={256}
                        level="H"
                        includeMargin={true}
                      />
                    </Paper>
                    <Typography variant="caption" color="text.secondary">
                      QR Value: {selectedSeat.qrCodeValue}
                    </Typography>
                  </>
                )}
              </Box>
            </DialogContent>
            <DialogActions>
              <Button onClick={handleCloseQRDialog}>Close</Button>
              <Button variant="contained" onClick={handleDownloadQR}>
                Download QR Code
              </Button>
            </DialogActions>
          </Dialog>
        </Box>
      </DashboardLayout>
    </ProtectedRoute>
  );
}
