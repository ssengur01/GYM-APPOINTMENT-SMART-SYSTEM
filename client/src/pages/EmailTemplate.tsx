import React, { useState } from 'react';
import EmailTemplateEditor from '../components/EmailTemplate/EmailTemplateEditor';
import api from '../config/api';
import './EmailTemplate.css';

const EmailTemplate: React.FC = () => {
  const [showPreview, setShowPreview] = useState(false);
  const [previewAppointmentId, setPreviewAppointmentId] = useState<string>('');
  const [previewContent, setPreviewContent] = useState<string>('');
  const [previewLoading, setPreviewLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const handleFormSuccess = () => {
    setSuccessMessage('Email şablonu başarıyla güncellendi');
    setTimeout(() => setSuccessMessage(null), 5000);
  };

  const handlePreviewClick = () => {
    setShowPreview(true);
    setError(null);
    setSuccessMessage(null);
    setPreviewContent('');
    setPreviewAppointmentId('');
  };

  const handlePreviewClose = () => {
    setShowPreview(false);
    setPreviewContent('');
    setPreviewAppointmentId('');
    setError(null);
  };

  const handlePreviewSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!previewAppointmentId || isNaN(Number(previewAppointmentId))) {
      setError('Lütfen geçerli bir randevu ID girin');
      return;
    }

    setPreviewLoading(true);
    setError(null);

    try {
      const response = await api.get(`/email-template/preview/${previewAppointmentId}`);
      if (response.data.success && response.data.data) {
        setPreviewContent(response.data.data.renderedBody);
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Önizleme oluşturulamadı');
      setPreviewContent('');
    } finally {
      setPreviewLoading(false);
    }
  };

  return (
    <div className="email-template-page">
      <div className="page-header">
        <div>
          <h1>📝 Email Şablonu</h1>
          <p className="page-description">
            Randevu hatırlatma maillerinin içeriğini özelleştirin
          </p>
        </div>
        <button
          className="btn btn-info"
          onClick={handlePreviewClick}
          title="Şablonu önizle"
        >
          👁️ Önizle
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}
      {successMessage && <div className="success-message">{successMessage}</div>}

      <div className="template-info-box">
        <h3>ℹ️ Bilgilendirme</h3>
        <ul>
          <li>
            <strong>Yer tutucular:</strong> Email içeriğinde yer tutucular kullanarak dinamik içerik ekleyebilirsiniz
          </li>
          <li>
            <strong>HTML desteği:</strong> Email içeriğinde HTML kullanarak zengin formatlamalar yapabilirsiniz
          </li>
          <li>
            <strong>Varsayılan şablon:</strong> Özel şablon tanımlamazsanız sistem varsayılan şablonu kullanır
          </li>
          <li>
            <strong>Önizleme:</strong> Şablonunuzu kaydetmeden önce gerçek bir randevu ile test edebilirsiniz
          </li>
        </ul>
      </div>

      <div className="template-tips-box">
        <h3>💡 İpuçları</h3>
        <div className="tips-list">
          <div className="tip-item">
            <span className="tip-icon">✅</span>
            <div>
              <strong>Kısa ve öz tutun:</strong> Müşteriler uzun emailleri okumayabilir
            </div>
          </div>
          <div className="tip-item">
            <span className="tip-icon">✅</span>
            <div>
              <strong>Önemli bilgileri vurgulayın:</strong> Tarih, saat ve yer bilgilerini belirgin yapın
            </div>
          </div>
          <div className="tip-item">
            <span className="tip-icon">✅</span>
            <div>
              <strong>İletişim bilgilerini ekleyin:</strong> Müşteriler soru sormak isteyebilir
            </div>
          </div>
          <div className="tip-item">
            <span className="tip-icon">✅</span>
            <div>
              <strong>Mobil uyumlu tasarlayın:</strong> Çoğu kişi emailleri telefondan okur
            </div>
          </div>
        </div>
      </div>

      <EmailTemplateEditor onSuccess={handleFormSuccess} />

      {showPreview && (
        <div className="modal-overlay" onClick={handlePreviewClose}>
          <div className="modal-content preview-modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>👁️ Email Önizleme</h2>
              <button className="close-btn" onClick={handlePreviewClose}>
                &times;
              </button>
            </div>
            <div className="modal-body">
              {!previewContent ? (
                <form onSubmit={handlePreviewSubmit} className="preview-form">
                  <p className="preview-instruction">
                    Şablonunuzu gerçek bir randevu ile önizlemek için randevu ID'sini girin:
                  </p>
                  <div className="form-group">
                    <label htmlFor="appointmentId">
                      Randevu ID <span className="required">*</span>
                    </label>
                    <input
                      type="number"
                      id="appointmentId"
                      value={previewAppointmentId}
                      onChange={(e) => setPreviewAppointmentId(e.target.value)}
                      placeholder="Örn: 123"
                      required
                      min="1"
                    />
                    <small className="form-hint">
                      Sistemde kayıtlı bir randevunun ID numarasını girin
                    </small>
                  </div>
                  <div className="preview-actions">
                    <button
                      type="button"
                      className="btn btn-secondary"
                      onClick={handlePreviewClose}
                      disabled={previewLoading}
                    >
                      İptal
                    </button>
                    <button
                      type="submit"
                      className="btn btn-primary"
                      disabled={previewLoading}
                    >
                      {previewLoading ? 'Yükleniyor...' : '👁️ Önizle'}
                    </button>
                  </div>
                </form>
              ) : (
                <div className="preview-content">
                  <div className="preview-toolbar">
                    <button
                      className="btn btn-secondary btn-sm"
                      onClick={() => {
                        setPreviewContent('');
                        setPreviewAppointmentId('');
                      }}
                    >
                      ← Geri
                    </button>
                  </div>
                  <div className="preview-frame">
                    <iframe
                      srcDoc={previewContent}
                      title="Email Preview"
                      sandbox="allow-same-origin"
                    />
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default EmailTemplate;
