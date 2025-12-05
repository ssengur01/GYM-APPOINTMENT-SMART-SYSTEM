import React, { useState, useEffect } from 'react';
import api from '../../config/api';
import './EmailSettingsForm.css';

interface EmailSettings {
  id: number;
  smtpHost: string;
  smtpPort: number;
  useSsl: boolean;
  senderEmail: string;
  senderName: string;
  isEnabled: boolean;
  lastTestedAt: string | null;
}

interface EmailSettingsFormProps {
  onSuccess?: () => void;
}

const EmailSettingsForm: React.FC<EmailSettingsFormProps> = ({ onSuccess }) => {
  const [formData, setFormData] = useState({
    smtpHost: '',
    smtpPort: 587,
    useSsl: true,
    senderEmail: '',
    senderName: '',
    password: '',
  });
  const [existingSettings, setExistingSettings] = useState<EmailSettings | null>(null);
  const [loading, setLoading] = useState(false);
  const [testing, setTesting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  useEffect(() => {
    loadSettings();
  }, []);

  const loadSettings = async () => {
    try {
      const response = await api.get('/email-settings');
      if (response.data.success && response.data.data) {
        const settings = response.data.data;
        setExistingSettings(settings);
        setFormData({
          smtpHost: settings.smtpHost,
          smtpPort: settings.smtpPort,
          useSsl: settings.useSsl,
          senderEmail: settings.senderEmail,
          senderName: settings.senderName,
          password: '', // Don't populate password for security
        });
      }
    } catch (err: any) {
      console.error('Email ayarları yüklenemedi:', err);
      // Don't show error if settings don't exist yet
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value, type, checked } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : type === 'number' ? parseInt(value) || 0 : value,
    }));
    setError(null);
    setSuccessMessage(null);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    setSuccessMessage(null);

    try {
      const response = await api.post('/email-settings', formData);
      if (response.data.success) {
        setSuccessMessage('Email ayarları başarıyla kaydedildi');
        await loadSettings(); // Reload to get updated lastTestedAt
        if (onSuccess) {
          onSuccess();
        }
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Email ayarları kaydedilemedi');
    } finally {
      setLoading(false);
    }
  };

  const handleTestConnection = async () => {
    setTesting(true);
    setError(null);
    setSuccessMessage(null);

    try {
      const response = await api.post('/email-settings/test');
      if (response.data.success) {
        setSuccessMessage('Test email başarıyla gönderildi. Lütfen gelen kutunuzu kontrol edin.');
        await loadSettings(); // Reload to get updated lastTestedAt
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Test email gönderilemedi');
    } finally {
      setTesting(false);
    }
  };

  const formatDate = (dateString: string | null) => {
    if (!dateString) return 'Henüz test edilmedi';
    const date = new Date(dateString);
    return date.toLocaleString('tr-TR', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  return (
    <div className="email-settings-form">
      <form onSubmit={handleSubmit}>
        {error && <div className="error-message">{error}</div>}
        {successMessage && <div className="success-message">{successMessage}</div>}

        <div className="form-section">
          <h3>SMTP Sunucu Ayarları</h3>
          
          <div className="form-group">
            <label htmlFor="smtpHost">
              SMTP Sunucu Adresi <span className="required">*</span>
            </label>
            <input
              type="text"
              id="smtpHost"
              name="smtpHost"
              value={formData.smtpHost}
              onChange={handleChange}
              placeholder="smtp.gmail.com"
              required
            />
            <small className="form-hint">
              Örnek: smtp.gmail.com, smtp.office365.com
            </small>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="smtpPort">
                SMTP Port <span className="required">*</span>
              </label>
              <input
                type="number"
                id="smtpPort"
                name="smtpPort"
                value={formData.smtpPort}
                onChange={handleChange}
                min="1"
                max="65535"
                required
              />
              <small className="form-hint">
                Genellikle 587 (TLS) veya 465 (SSL)
              </small>
            </div>

            <div className="form-group">
              <label htmlFor="useSsl" className="checkbox-label">
                <input
                  type="checkbox"
                  id="useSsl"
                  name="useSsl"
                  checked={formData.useSsl}
                  onChange={handleChange}
                />
                <span>SSL/TLS Kullan</span>
              </label>
              <small className="form-hint">
                Güvenli bağlantı için önerilir
              </small>
            </div>
          </div>
        </div>

        <div className="form-section">
          <h3>Gönderici Bilgileri</h3>
          
          <div className="form-group">
            <label htmlFor="senderEmail">
              Gönderici Email Adresi <span className="required">*</span>
            </label>
            <input
              type="email"
              id="senderEmail"
              name="senderEmail"
              value={formData.senderEmail}
              onChange={handleChange}
              placeholder="info@studyonuz.com"
              required
            />
            <small className="form-hint">
              Hatırlatma mailleri bu adresten gönderilecek
            </small>
          </div>

          <div className="form-group">
            <label htmlFor="senderName">
              Gönderici Adı <span className="required">*</span>
            </label>
            <input
              type="text"
              id="senderName"
              name="senderName"
              value={formData.senderName}
              onChange={handleChange}
              placeholder="Stüdyo Adınız"
              required
            />
            <small className="form-hint">
              Maillerde görünecek gönderici adı
            </small>
          </div>

          <div className="form-group">
            <label htmlFor="password">
              Email Şifresi <span className="required">*</span>
            </label>
            <input
              type="password"
              id="password"
              name="password"
              value={formData.password}
              onChange={handleChange}
              placeholder={existingSettings ? '••••••••' : 'Email şifreniz'}
              required={!existingSettings}
            />
            <small className="form-hint">
              {existingSettings 
                ? 'Şifreyi değiştirmek için yeni şifre girin, değiştirmemek için boş bırakın'
                : 'Email hesabınızın şifresi veya uygulama şifresi'}
            </small>
          </div>
        </div>

        {existingSettings?.lastTestedAt && (
          <div className="last-tested-info">
            <span className="info-icon">ℹ️</span>
            <span>Son test: {formatDate(existingSettings.lastTestedAt)}</span>
          </div>
        )}

        <div className="form-actions">
          <button
            type="button"
            className="btn btn-secondary"
            onClick={handleTestConnection}
            disabled={testing || loading || !existingSettings}
            title={!existingSettings ? 'Önce ayarları kaydetmelisiniz' : 'Test email gönder'}
          >
            {testing ? 'Test Ediliyor...' : '📧 Bağlantıyı Test Et'}
          </button>
          <button type="submit" className="btn btn-primary" disabled={loading || testing}>
            {loading ? 'Kaydediliyor...' : '💾 Kaydet'}
          </button>
        </div>
        
        {!existingSettings && (
          <div className="info-message">
            ℹ️ Test özelliğini kullanmak için önce ayarları kaydetmelisiniz.
          </div>
        )}
      </form>
    </div>
  );
};

export default EmailSettingsForm;
