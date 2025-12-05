import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import './Reports.css';

const Reports: React.FC = () => {
  const { t } = useTranslation();
  const navigate = useNavigate();

  const reportCards = [
    {
      title: t('reports.primReports'),
      description: 'Eğitmen prim raporlarını görüntüleyin, aylık özetleri inceleyin ve ödemeleri yönetin.',
      icon: '💰',
      path: '/reports/prim',
      color: '#007bff',
    },
    {
      title: t('reports.customerAnalytics'),
      description: 'Müşteri seviyelerine göre analizler yapın ve detaylı istatistikleri görüntüleyin.',
      icon: '📊',
      path: '/reports/customer-analytics',
      color: '#28a745',
    },
    {
      title: 'Telafi ve İptal Raporları',
      description: 'İptal edilen randevuları ve telafi kredilerini görüntüleyin, analiz edin ve dışa aktarın.',
      icon: '🔄',
      path: '/reports/compensation',
      color: '#dc3545',
    },
  ];

  return (
    <div className="reports-container">
      <h1>{t('reports.title')}</h1>
      <p className="reports-subtitle">
        Sistemdeki tüm raporlara ve analizlere buradan erişebilirsiniz.
      </p>

      <div className="report-cards-grid">
        {reportCards.map((card) => (
          <div
            key={card.path}
            className="report-card"
            onClick={() => navigate(card.path)}
            style={{ borderTopColor: card.color }}
          >
            <div className="report-icon" style={{ backgroundColor: card.color }}>
              {card.icon}
            </div>
            <h2>{card.title}</h2>
            <p>{card.description}</p>
            <button className="view-report-btn" style={{ backgroundColor: card.color }}>
              Raporu Görüntüle →
            </button>
          </div>
        ))}
      </div>
    </div>
  );
};

export default Reports;
