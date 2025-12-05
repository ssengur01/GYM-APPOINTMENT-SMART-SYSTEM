import React, { useState, useEffect } from 'react';
import api from '../../config/api';
import './EmailTemplateEditor.css';

interface EmailTemplate {
  id: number;
  subject: string;
  bodyTemplate: string;
  isDefault: boolean;
}

interface EmailTemplateEditorProps {
  onSuccess?: () => void;
}

const EmailTemplateEditor: React.FC<EmailTemplateEditorProps> = ({ onSuccess }) => {
  const [formData, setFormData] = useState({
    subject: '',
    bodyTemplate: '',
  });
  const [defaultTemplate, setDefaultTemplate] = useState<EmailTemplate | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const [showPlaceholders, setShowPlaceholders] = useState(false);

  const placeholders = [
    { key: '{{CustomerName}}', description: 'Müşteri adı' },
    { key: '{{AppointmentDate}}', description: 'Randevu tarihi ve saati' },
    { key: '{{TrainerName}}', description: 'Eğitmen adı' },
    { key: '{{RoomName}}', description: 'Salon adı' },
    { key: '{{TenantName}}', description: 'Stüdyo adı' },
    { key: '{{TenantEmail}}', description: 'Stüdyo email adresi' },
    { key: '{{TenantPhone}}', description: 'Stüdyo telefon numarası' },
  ];

  useEffect(() => {
    loadTemplate();
    loadDefaultTemplate();
  }, []);

  const loadTemplate = async () => {
    try {
      const response = await api.get('/email-template');
      if (response.data.success && response.data.data) {
        const template = response.data.data;
        setFormData({
          subject: template.subject,
          bodyTemplate: template.bodyTemplate,
        });
      }
    } catch (err: any) {
      console.error('Email şablonu yüklenemedi:', err);
      // Don't show error if template doesn't exist yet
    }
  };

  const loadDefaultTemplate = async () => {
    try {
      const response = await api.get('/email-template/default');
      if (response.data.success && response.data.data) {
        setDefaultTemplate(response.data.data);
      }
    } catch (err: any) {
      console.error('Varsayılan şablon yüklenemedi:', err);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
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
      const response = await api.post('/email-template', formData);
      if (response.data.success) {
        setSuccessMessage('Email şablonu başarıyla kaydedildi');
        await loadTemplate(); // Reload to get updated template
        if (onSuccess) {
          onSuccess();
        }
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Email şablonu kaydedilemedi');
    } finally {
      setLoading(false);
    }
  };

  const handleLoadDefault = () => {
    if (defaultTemplate) {
      setFormData({
        subject: defaultTemplate.subject,
        bodyTemplate: defaultTemplate.bodyTemplate,
      });
      setSuccessMessage('Varsayılan şablon yüklendi');
      setError(null);
    }
  };

  const insertPlaceholder = (placeholder: string) => {
    const textarea = document.getElementById('bodyTemplate') as HTMLTextAreaElement;
    if (textarea) {
      const start = textarea.selectionStart;
      const end = textarea.selectionEnd;
      const text = formData.bodyTemplate;
      const before = text.substring(0, start);
      const after = text.substring(end);
      
      setFormData((prev) => ({
        ...prev,
        bodyTemplate: before + placeholder + after,
      }));

      // Set cursor position after inserted placeholder
      setTimeout(() => {
        textarea.focus();
        textarea.setSelectionRange(start + placeholder.length, start + placeholder.length);
      }, 0);
    }
  };

  return (
    <div className="email-template-editor">
      <form onSubmit={handleSubmit}>
        {error && <div className="error-message">{error}</div>}
        {successMessage && <div className="success-message">{successMessage}</div>}

        <div className="form-section">
          <h3>Email Şablonu</h3>
          
          <div className="form-group">
            <label htmlFor="subject">
              Email Konusu <span className="required">*</span>
            </label>
            <input
              type="text"
              id="subject"
              name="subject"
              value={formData.subject}
              onChange={handleChange}
              placeholder="Randevu Hatırlatma - {{TenantName}}"
              required
            />
            <small className="form-hint">
              Email konusu. Yer tutucular kullanabilirsiniz.
            </small>
          </div>

          <div className="form-group">
            <div className="label-with-button">
              <label htmlFor="bodyTemplate">
                Email İçeriği <span className="required">*</span>
              </label>
              <button
                type="button"
                className="btn btn-link"
                onClick={() => setShowPlaceholders(!showPlaceholders)}
              >
                {showPlaceholders ? '▼' : '▶'} Yer Tutucular
              </button>
            </div>

            {showPlaceholders && (
              <div className="placeholders-panel">
                <p className="placeholders-title">Kullanılabilir Yer Tutucular:</p>
                <div className="placeholders-grid">
                  {placeholders.map((ph) => (
                    <button
                      key={ph.key}
                      type="button"
                      className="placeholder-button"
                      onClick={() => insertPlaceholder(ph.key)}
                      title={`Eklemek için tıklayın: ${ph.description}`}
                    >
                      <code>{ph.key}</code>
                      <span className="placeholder-desc">{ph.description}</span>
                    </button>
                  ))}
                </div>
                <small className="form-hint">
                  Yer tutucuları eklemek için tıklayın veya manuel olarak yazın
                </small>
              </div>
            )}

            <textarea
              id="bodyTemplate"
              name="bodyTemplate"
              value={formData.bodyTemplate}
              onChange={handleChange}
              rows={15}
              placeholder="Email içeriğini buraya yazın. HTML kullanabilirsiniz."
              required
            />
            <small className="form-hint">
              HTML formatında email içeriği. Yer tutucular email gönderilirken gerçek verilerle değiştirilecektir.
            </small>
          </div>
        </div>

        <div className="form-actions">
          <button
            type="button"
            className="btn btn-secondary"
            onClick={handleLoadDefault}
            disabled={loading || !defaultTemplate}
          >
            📄 Varsayılan Şablonu Yükle
          </button>
          <button type="submit" className="btn btn-primary" disabled={loading}>
            {loading ? 'Kaydediliyor...' : '💾 Kaydet'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default EmailTemplateEditor;
