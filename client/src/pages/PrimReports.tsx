import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import './PrimReports.css';

interface Trainer {
  id: number;
  firstName: string;
  lastName: string;
}

interface PrimReport {
  bonusId: number;
  trainerId: number;
  trainerName: string;
  dersTarihi: string;
  dersTipi: string;
  paketBilgisi: string;
  hesaplananPrimTutari: number;
  odemeDurumu: boolean;
  odemeTarihi: string | null;
  musteriAdi: string;
  appointmentId: number;
}

interface MonthlyPrimSummary {
  trainerId: number;
  trainerName: string;
  year: number;
  month: number;
  totalDersler: number;
  normalDersler: number;
  fazlaMesaiDersler: number;
  resmiTatilDersler: number;
  totalPrimAmount: number;
  paidAmount: number;
  unpaidAmount: number;
  details: PrimReport[];
}

const PrimReports: React.FC = () => {
  const { t } = useTranslation();
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [selectedTrainer, setSelectedTrainer] = useState<number | null>(null);
  const [viewMode, setViewMode] = useState<'monthly' | 'detailed'>('monthly');
  const [selectedYear, setSelectedYear] = useState<number>(new Date().getFullYear());
  const [selectedMonth, setSelectedMonth] = useState<number>(new Date().getMonth() + 1);
  const [startDate, setStartDate] = useState<string>('');
  const [endDate, setEndDate] = useState<string>('');
  const [monthlyData, setMonthlyData] = useState<MonthlyPrimSummary[]>([]);
  const [detailedData, setDetailedData] = useState<PrimReport[]>([]);
  const [selectedBonuses, setSelectedBonuses] = useState<Set<number>>(new Set());
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadTrainers();
  }, []);

  const loadTrainers = async () => {
    try {
      const response = await api.get('/trainer');
      setTrainers(response.data);
    } catch (err) {
      console.error('Error loading trainers:', err);
    }
  };

  const generateReport = async () => {
    setLoading(true);
    setError(null);
    try {
      if (viewMode === 'monthly') {
        if (selectedTrainer) {
          const response = await api.get(
            `/bonus/reports/trainer/${selectedTrainer}/monthly?year=${selectedYear}&month=${selectedMonth}`
          );
          console.log('Monthly report response:', response.data);
          setMonthlyData([response.data]);
        } else {
          const response = await api.get(
            `/bonus/reports/monthly?year=${selectedYear}&month=${selectedMonth}`
          );
          console.log('All trainers monthly report response:', response.data);
          setMonthlyData(response.data);
        }
      } else {
        if (!selectedTrainer || !startDate || !endDate) {
          setError(t('common.validationError'));
          return;
        }
        const response = await api.get(
          `/bonus/reports/trainer/${selectedTrainer}?startDate=${startDate}&endDate=${endDate}`
        );
        setDetailedData(response.data);
      }
    } catch (err: any) {
      setError(err.response?.data?.message || t('reports.loadError'));
    } finally {
      setLoading(false);
    }
  };

  const toggleBonusSelection = (bonusId: number) => {
    const newSelection = new Set(selectedBonuses);
    if (newSelection.has(bonusId)) {
      newSelection.delete(bonusId);
    } else {
      newSelection.add(bonusId);
    }
    setSelectedBonuses(newSelection);
  };

  const markAsPaid = async (bonusIds: number[]) => {
    try {
      if (bonusIds.length === 1) {
        await api.post(`/bonus/payments/${bonusIds[0]}/mark-paid`);
      } else {
        await api.post('/bonus/payments/mark-paid-bulk', { bonusIds });
      }
      alert(t('reports.markPaidSuccess'));
      generateReport();
      setSelectedBonuses(new Set());
    } catch (err: any) {
      alert(err.response?.data?.message || t('reports.markPaidError'));
    }
  };

  const formatCurrency = (amount: number) => {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: 'TRY',
    }).format(amount);
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('tr-TR');
  };

  const months = [
    { value: 1, label: 'Ocak' },
    { value: 2, label: 'Şubat' },
    { value: 3, label: 'Mart' },
    { value: 4, label: 'Nisan' },
    { value: 5, label: 'Mayıs' },
    { value: 6, label: 'Haziran' },
    { value: 7, label: 'Temmuz' },
    { value: 8, label: 'Ağustos' },
    { value: 9, label: 'Eylül' },
    { value: 10, label: 'Ekim' },
    { value: 11, label: 'Kasım' },
    { value: 12, label: 'Aralık' },
  ];

  const years = Array.from({ length: 5 }, (_, i) => new Date().getFullYear() - i);

  return (
    <div className="prim-reports-container">
      <h1>{t('reports.primReports')}</h1>

      <div className="report-controls">
        <div className="control-group">
          <label>{t('reports.selectTrainer')}</label>
          <select
            value={selectedTrainer || ''}
            onChange={(e) => setSelectedTrainer(e.target.value ? Number(e.target.value) : null)}
          >
            <option value="">{t('reports.allTrainers')}</option>
            {trainers.map((trainer) => (
              <option key={trainer.id} value={trainer.id}>
                {trainer.firstName} {trainer.lastName}
              </option>
            ))}
          </select>
        </div>

        <div className="control-group">
          <label>{t('common.status')}</label>
          <div className="view-mode-buttons">
            <button
              className={viewMode === 'monthly' ? 'active' : ''}
              onClick={() => setViewMode('monthly')}
            >
              {t('reports.monthlyView')}
            </button>
            <button
              className={viewMode === 'detailed' ? 'active' : ''}
              onClick={() => setViewMode('detailed')}
            >
              {t('reports.detailedView')}
            </button>
          </div>
        </div>

        {viewMode === 'monthly' ? (
          <>
            <div className="control-group">
              <label>{t('reports.selectYear')}</label>
              <select value={selectedYear} onChange={(e) => setSelectedYear(Number(e.target.value))}>
                {years.map((year) => (
                  <option key={year} value={year}>
                    {year}
                  </option>
                ))}
              </select>
            </div>

            <div className="control-group">
              <label>{t('reports.selectMonth')}</label>
              <select value={selectedMonth} onChange={(e) => setSelectedMonth(Number(e.target.value))}>
                {months.map((month) => (
                  <option key={month.value} value={month.value}>
                    {month.label}
                  </option>
                ))}
              </select>
            </div>
          </>
        ) : (
          <>
            <div className="control-group">
              <label>{t('reports.startDate')}</label>
              <input
                type="date"
                value={startDate}
                onChange={(e) => setStartDate(e.target.value)}
              />
            </div>

            <div className="control-group">
              <label>{t('reports.endDate')}</label>
              <input
                type="date"
                value={endDate}
                onChange={(e) => setEndDate(e.target.value)}
              />
            </div>
          </>
        )}

        <button className="btn-primary" onClick={generateReport} disabled={loading}>
          {loading ? t('common.loading') : t('reports.generateReport')}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {viewMode === 'monthly' && monthlyData.length > 0 && (
        <div className="monthly-summaries">
          {monthlyData.map((summary) => (
            <div key={summary.trainerId} className="monthly-summary-card">
              <h3>{summary.trainerName}</h3>
              <div className="summary-stats">
                <div className="stat">
                  <span className="stat-label">Toplam Ders:</span>
                  <span className="stat-value">{summary.totalDersler}</span>
                </div>
                <div className="stat">
                  <span className="stat-label">Normal Dersler:</span>
                  <span className="stat-value">{summary.normalDersler}</span>
                </div>
                <div className="stat">
                  <span className="stat-label">Fazla Mesai Dersler:</span>
                  <span className="stat-value">{summary.fazlaMesaiDersler}</span>
                </div>
                <div className="stat">
                  <span className="stat-label">Resmi Tatil Dersler:</span>
                  <span className="stat-value highlight">{summary.resmiTatilDersler}</span>
                </div>
                <div className="stat">
                  <span className="stat-label">Toplam Prim:</span>
                  <span className="stat-value">{formatCurrency(summary.totalPrimAmount)}</span>
                </div>
                <div className="stat">
                  <span className="stat-label">Ödenen Tutar:</span>
                  <span className="stat-value paid">{formatCurrency(summary.paidAmount)}</span>
                </div>
                <div className="stat">
                  <span className="stat-label">Ödenmemiş Tutar:</span>
                  <span className="stat-value unpaid">{formatCurrency(summary.unpaidAmount)}</span>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}

      {viewMode === 'detailed' && detailedData.length > 0 && (
        <div className="detailed-report">
          {selectedBonuses.size > 0 && (
            <div className="bulk-actions">
              <button
                className="btn-primary"
                onClick={() => markAsPaid(Array.from(selectedBonuses))}
              >
                {t('reports.markSelectedAsPaid')} ({selectedBonuses.size})
              </button>
            </div>
          )}

          <table className="report-table">
            <thead>
              <tr>
                <th>
                  <input
                    type="checkbox"
                    checked={selectedBonuses.size === detailedData.filter(d => !d.odemeDurumu).length}
                    onChange={(e) => {
                      if (e.target.checked) {
                        setSelectedBonuses(new Set(detailedData.filter(d => !d.odemeDurumu).map(d => d.bonusId)));
                      } else {
                        setSelectedBonuses(new Set());
                      }
                    }}
                  />
                </th>
                <th>{t('reports.lessonDate')}</th>
                <th>{t('reports.customerName')}</th>
                <th>{t('reports.lessonType')}</th>
                <th>{t('reports.packageInfo')}</th>
                <th>{t('reports.bonusAmount')}</th>
                <th>{t('reports.paymentStatus')}</th>
                <th>{t('reports.paymentDate')}</th>
                <th>{t('common.actions')}</th>
              </tr>
            </thead>
            <tbody>
              {detailedData.map((report) => (
                <tr key={report.bonusId}>
                  <td>
                    {!report.odemeDurumu && (
                      <input
                        type="checkbox"
                        checked={selectedBonuses.has(report.bonusId)}
                        onChange={() => toggleBonusSelection(report.bonusId)}
                      />
                    )}
                  </td>
                  <td>{formatDate(report.dersTarihi)}</td>
                  <td>{report.musteriAdi}</td>
                  <td>
                    <span className={`lesson-type ${report.dersTipi === 'Fazla Mesai' ? 'overtime' : 'normal'}`}>
                      {report.dersTipi === 'Fazla Mesai' ? t('reports.overtime') : t('reports.normal')}
                    </span>
                  </td>
                  <td>{report.paketBilgisi}</td>
                  <td className="amount">{formatCurrency(report.hesaplananPrimTutari)}</td>
                  <td>
                    <span className={`payment-status ${report.odemeDurumu ? 'paid' : 'unpaid'}`}>
                      {report.odemeDurumu ? t('reports.paid') : t('reports.unpaid')}
                    </span>
                  </td>
                  <td>{report.odemeTarihi ? formatDate(report.odemeTarihi) : '-'}</td>
                  <td>
                    {!report.odemeDurumu && (
                      <button
                        className="btn-small"
                        onClick={() => markAsPaid([report.bonusId])}
                      >
                        {t('reports.markAsPaid')}
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {!loading && viewMode === 'monthly' && monthlyData.length === 0 && (
        <div className="no-data">{t('reports.noData')}</div>
      )}

      {!loading && viewMode === 'detailed' && detailedData.length === 0 && (
        <div className="no-data">{t('reports.noData')}</div>
      )}
    </div>
  );
};

export default PrimReports;
