import React, { useState, useEffect } from 'react';
import api from '../../config/api';
import './ViewCredentialsModal.css';

interface ViewCredentialsModalProps {
  tenantId: number;
  tenantName: string;
  onClose: () => void;
}

interface AdminCredentials {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

const ViewCredentialsModal: React.FC<ViewCredentialsModalProps> = ({ tenantId, tenantName, onClose }) => {
  const [credentials, setCredentials] = useState<AdminCredentials | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showPassword, setShowPassword] = useState(false);

  useEffect(() => {
    loadCredentials();
  }, [tenantId]);

  const loadCredentials = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get(`/tenant/admin-credentials/${tenantId}`);
      setCredentials(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Yönetici bilgileri yüklenemedi');
    } finally {
      setLoading(false);
    }
  };

  const copyToClipboard = (text: string, label: string) => {
    navigator.clipboard.writeText(text);
    alert(`${label} panoya kopyalandı!`);
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content credentials-modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>👤 Yönetici Bilgileri</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <div className="modal-body">
          {loading ? (
            <div className="loading">Yükleniyor...</div>
          ) : error ? (
            <div className="error-message">{error}</div>
          ) : credentials ? (
            <div className="credentials-content">
              <div className="tenant-info">
                <h3>🏢 {tenantName}</h3>
              </div>

              <div className="credential-item">
                <label>📧 E-posta:</label>
                <div className="credential-value">
                  <input type="text" value={credentials.email} readOnly />
                  <button
                    className="btn-copy"
                    onClick={() => copyToClipboard(credentials.email, 'E-posta')}
                    title="Kopyala"
                  >
                    📋
                  </button>
                </div>
              </div>

              <div className="credential-item">
                <label>🔑 Şifre:</label>
                <div className="credential-value">
                  <input
                    type={showPassword ? 'text' : 'password'}
                    value={credentials.password}
                    readOnly
                  />
                  <button
                    className="btn-toggle-password"
                    onClick={() => setShowPassword(!showPassword)}
                    title={showPassword ? 'Gizle' : 'Göster'}
                  >
                    {showPassword ? '🙈' : '👁️'}
                  </button>
                  <button
                    className="btn-copy"
                    onClick={() => copyToClipboard(credentials.password, 'Şifre')}
                    title="Kopyala"
                  >
                    📋
                  </button>
                </div>
              </div>

              <div className="info-note">
                <p>ℹ️ Bu bilgiler sadece görüntüleme amaçlıdır.</p>
                <p>Güvenlik nedeniyle şifreler hash'lenmiş olarak saklanır.</p>
              </div>
            </div>
          ) : (
            <div className="no-data">Yönetici bilgisi bulunamadı</div>
          )}
        </div>

        <div className="modal-footer">
          <button className="btn btn-secondary" onClick={onClose}>
            Kapat
          </button>
        </div>
      </div>
    </div>
  );
};

export default ViewCredentialsModal;
