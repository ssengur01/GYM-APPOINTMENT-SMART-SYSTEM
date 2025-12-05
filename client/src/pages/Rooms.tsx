import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import RoomForm from '../components/Rooms/RoomForm';
import LoadingSpinner from '../components/common/LoadingSpinner';
import { showSuccess, showError, getErrorMessage } from '../utils/toast';
import './Trainers.css';

interface Room {
  id: number;
  name: string;
  capacity: number;
  isActive: boolean;
}

const Rooms: React.FC = () => {
  const { t } = useTranslation();
  const [rooms, setRooms] = useState<Room[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [editingRoom, setEditingRoom] = useState<Room | null>(null);

  useEffect(() => {
    loadRooms();
  }, []);

  const loadRooms = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/room');
      setRooms(response.data);
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('rooms.loadError'));
      setError(errorMsg);
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = () => {
    setEditingRoom(null);
    setShowForm(true);
  };

  const handleEdit = (room: Room) => {
    setEditingRoom(room);
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm(t('rooms.deleteConfirm'))) {
      return;
    }

    try {
      setLoading(true);
      await api.delete(`/room/${id}`);
      showSuccess(t('rooms.deleteSuccess'));
      loadRooms();
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('rooms.deleteError'));
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const handleFormClose = () => {
    setShowForm(false);
    setEditingRoom(null);
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingRoom(null);
    loadRooms();
  };

  if (loading) {
    return <LoadingSpinner fullScreen />;
  }

  return (
    <div className="trainers-page">
      <div className="page-header">
        <h1>{t('rooms.title')}</h1>
        <button className="btn btn-primary" onClick={handleAdd}>
          {t('rooms.addRoom')}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {rooms.length === 0 ? (
        <div className="empty-state">{t('rooms.noRooms')}</div>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>{t('common.name')}</th>
              <th>{t('common.capacity')}</th>
              <th>{t('common.status')}</th>
              <th>{t('common.actions')}</th>
            </tr>
          </thead>
          <tbody>
            {rooms.map((room) => (
              <tr key={room.id}>
                <td>{room.name}</td>
                <td>{room.capacity}</td>
                <td>
                  <span className={`status-badge ${room.isActive ? 'active' : 'inactive'}`}>
                    {room.isActive ? t('common.active') : t('common.inactive')}
                  </span>
                </td>
                <td>
                  <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(room)}>
                    {t('common.edit')}
                  </button>
                  <button className="btn btn-sm btn-danger" onClick={() => handleDelete(room.id)}>
                    {t('common.delete')}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {showForm && (
        <RoomForm
          room={editingRoom}
          onClose={handleFormClose}
          onSuccess={handleFormSuccess}
        />
      )}
    </div>
  );
};

export default Rooms;
