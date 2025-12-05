import React, { useState } from 'react';
import EmailSettingsForm from '../components/EmailSettings/EmailSettingsForm';
import api from '../config/api';
import './EmailSettings.css';

const EmailSettings: React.FC = () => {
  const [showDeleteConfirm, setShowDeleteConfirm] = useState(false);
  const [deleting, setDeleting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const [refreshKey, setRefreshKey] = useState(0);

  const handleFormSuccess = () => {
    setSuccessMessage('Email ayarları başarıyla güncellendi');
    setTimeout(() => setSuccessMessage(null), 5000);
  };

  const handleDeleteClick = () => {
    setShowDeleteConfirm(true);
    setError(null);
    setSuccessMessage(null);
  };

  const handleDeleteConfirm = async () => {
    setDeleting(true);
    setError(null);
    setSuccessMessage(null);

    try {
      const response = await api.delete('/email-settings');
      if (response.data.success) {
        setSuccessMessage('Email ayarları başarıyla silindi');
        setShowDeleteConfirm(false);
        // Refresh the form to show empty state
        setRefreshKey(prev => prev + 1);
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Email ayarları silinemedi');
    } finally {
      setDeleting(false);
    }
  };

  const handleDeleteCancel = () => {
    setShowDeleteConfirm(false);
  };

  return (
    <div className="email-settings-page">
      <div className="page-header">
        <div>
          <h1>📧 Email Ayarları</h1>
          <p className="page-description">
            Randevu hatırlatma maillerinin gönderileceği email hesabını yapılandırın
          </p>
        </div>
        <button
          className="btn btn-danger"
          onClick={handleDeleteClick}
          title="Email ayarlarını sil"
        >
          🗑️ Ayarları Sil
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}
      {successMessage && <div className="success-message">{successMessage}</div>}

      <div className="settings-info-box">
        <h3>ℹ️ Bilgilendirme</h3>
        <ul>
          <li>
            <strong>Randevu hatırlatmaları:</strong> Müşterilerinize randevularından 24 saat önce otomatik email gönderilir
          </li>
          <li>
            <strong>SMTP ayarları:</strong> Gmail, Outlook veya kurumsal email hesabınızı kullanabilirsiniz
          </li>
          <li>
            <strong>Güvenlik:</strong> Email şifreniz güvenli bir şekilde şifrelenerek saklanır
          </li>
          <li>
            <strong>Test önerisi:</strong> Ayarları kaydettikten sonra "Bağlantıyı Test Et" butonuna tıklayarak email gönderimini test edin
          </li>
        </ul>
      </div>

      <div className="settings-tips-box">
        <h3>💡 Popüler Email Sağlayıcıları için Ayarlar</h3>
        <div className="tips-grid">
          <div className="tip-card">
            <h4>Gmail</h4>
            <p><strong>SMTP:</strong> smtp.gmail.com</p>
            <p><strong>Port:</strong> 587</p>
            <p><strong>SSL:</strong> Evet</p>
            <p className="tip-note">
              Not: Gmail için "Uygulama Şifresi" oluşturmanız gerekebilir
            </p>
          </div>
          <div className="tip-card">
            <h4>Outlook / Office 365</h4>
            <p><strong>SMTP:</strong> smtp.office365.com</p>
            <p><strong>Port:</strong> 587</p>
            <p><strong>SSL:</strong> Evet</p>
          </div>
          <div className="tip-card">
            <h4>Yahoo Mail</h4>
            <p><strong>SMTP:</strong> smtp.mail.yahoo.com</p>
            <p><strong>Port:</strong> 587</p>
            <p><strong>SSL:</strong> Evet</p>
          </div>
        </div>
      </div>

      <EmailSettingsForm key={refreshKey} onSuccess={handleFormSuccess} />

      {showDeleteConfirm && (
        <div className="modal-overlay" onClick={handleDeleteCancel}>
          <div className="modal-content confirm-dialog" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>⚠️ Email Ayarlarını Sil</h2>
              <button className="close-btn" onClick={handleDeleteCancel}>
                &times;
              </button>
            </div>
            <div className="modal-body">
              <p>
                Email ayarlarını silmek istediğinizden emin misiniz?
              </p>
              <p className="warning-text">
                Bu işlem geri alınamaz ve randevu hatırlatma mailleri gönderilemeyecektir.
              </p>
            </div>
            <div className="modal-actions">
              <button
                className="btn btn-secondary"
                onClick={handleDeleteCancel}
                disabled={deleting}
              >
                İptal
              </button>
              <button
                className="btn btn-danger"
                onClick={handleDeleteConfirm}
                disabled={deleting}
              >
                {deleting ? 'Siliniyor...' : 'Evet, Sil'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default EmailSettings;
