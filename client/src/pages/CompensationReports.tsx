import React, { useState, useEffect } from 'react';
import api from '../config/api';
import LoadingSpinner from '../components/common/LoadingSpinner';
import { showError, showWarning, getErrorMessage } from '../utils/toast';
import './CompensationReports.css';



interface CancelledAppointment {
  appointmentId: number;
  appointmentDate: string;
  durationMinutes: number;
  customerName: string;
  trainerName: string;
  roomName: string;
  cancelledAt: string;
  cancelledByUser: string;
  status: string;
  hasCompensationCredit: boolean;
  compensationCreditId?: number;
  compensationCreditUsed?: boolean;
  compensationCreditExpired?: boolean;
  compensationCreditExpiresAt?: string;
}

interface CompensationCredit {
  id: number;
  customerId: number;
  customerName: string;
  missedAppointmentId: number;
  missedAppointmentDate: string;
  missedAppointmentTrainer: string;
  missedAppointmentRoom: string;
  durationMinutes: number;
  createdAt: string;
  expiresAt: string;
  isUsed: boolean;
  usedInAppointmentId?: number;
  usedAt?: string;
  isExpired: boolean;
  isActive: boolean;
}

interface CompensationCreditsGrouped {
  activeCredits: CompensationCredit[];
  usedCredits: CompensationCredit[];
  expiredCredits: CompensationCredit[];
}

interface CompensationStatistics {
  totalCreated: number;
  totalUsed: number;
  totalExpired: number;
  totalActive: number;
  totalCreatedHours: number;
  totalUsedHours: number;
  totalExpiredHours: number;
  totalActiveHours: number;
  usageRate: number;
  expirationRate: number;
}

interface Customer {
  id: number;
  firstName: string;
  lastName: string;
}

interface Trainer {
  id: number;
  firstName: string;
  lastName: string;
}

const CompensationReports: React.FC = () => {
  const [loading, setLoading] = useState(false);
  const [activeTab, setActiveTab] = useState<'cancelled' | 'credits'>('cancelled');
  
  // Cancelled appointments state
  const [cancelledAppointments, setCancelledAppointments] = useState<CancelledAppointment[]>([]);
  const [cancelledStartDate, setCancelledStartDate] = useState<string>('');
  const [cancelledEndDate, setCancelledEndDate] = useState<string>('');
  const [cancelledFilterCustomer, setCancelledFilterCustomer] = useState<string>('');
  const [cancelledFilterTrainer, setCancelledFilterTrainer] = useState<string>('');
  
  // Autocomplete state
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [showCustomerSuggestions, setShowCustomerSuggestions] = useState(false);
  const [showTrainerSuggestions, setShowTrainerSuggestions] = useState(false);
  const [showCreditsCustomerSuggestions, setShowCreditsCustomerSuggestions] = useState(false);
  
  // Compensation credits state
  const [creditsGrouped, setCreditsGrouped] = useState<CompensationCreditsGrouped>({
    activeCredits: [],
    usedCredits: [],
    expiredCredits: []
  });
  const [statistics, setStatistics] = useState<CompensationStatistics | null>(null);
  const [creditsFilterCustomer, setCreditsFilterCustomer] = useState<string>('');
  const [selectedCustomerId, setSelectedCustomerId] = useState<number | null>(null);
  const [statsStartDate, setStatsStartDate] = useState<string>('');
  const [statsEndDate, setStatsEndDate] = useState<string>('');

  useEffect(() => {
    // Load customers and trainers for autocomplete
    loadCustomers();
    loadTrainers();
  }, []);

  useEffect(() => {
    if (activeTab === 'cancelled') {
      fetchCancelledAppointments();
    } else {
      fetchCompensationCredits();
      fetchStatistics();
    }
  }, [activeTab]);

  const loadCustomers = async () => {
    try {
      const response = await api.get('/customer');
      setCustomers(response.data);
    } catch (error) {
      console.error('Error loading customers:', error);
    }
  };

  const loadTrainers = async () => {
    try {
      const response = await api.get('/trainer');
      setTrainers(response.data);
    } catch (error) {
      console.error('Error loading trainers:', error);
    }
  };

  const fetchCancelledAppointments = async () => {
    setLoading(true);
    try {
      const params = new URLSearchParams();
      
      if (cancelledStartDate) params.append('startDate', cancelledStartDate);
      if (cancelledEndDate) params.append('endDate', cancelledEndDate);
      
      const response = await api.get(
        `/appointment/reports/cancelled?${params.toString()}`
      );
      
      if (response.data.success) {
        setCancelledAppointments(response.data.data);
      }
    } catch (error: any) {
      const errorMsg = getErrorMessage(error, 'İptal raporu yüklenemedi');
      showError(errorMsg);
      console.error('Error fetching cancelled appointments:', error);
    } finally {
      setLoading(false);
    }
  };

  const fetchCompensationCredits = async () => {
    setLoading(true);
    try {
      const params = new URLSearchParams();
      
      // Use selected customer ID if available
      if (selectedCustomerId) params.append('customerId', selectedCustomerId.toString());
      
      const response = await api.get(
        `/appointment/reports/compensation-credits-grouped?${params.toString()}`
      );
      
      if (response.data.success) {
        setCreditsGrouped(response.data.data);
      }
    } catch (error: any) {
      const errorMsg = getErrorMessage(error, 'Telafi kredileri yüklenemedi');
      showError(errorMsg);
      console.error('Error fetching compensation credits:', error);
    } finally {
      setLoading(false);
    }
  };

  const fetchStatistics = async () => {
    try {
      const params = new URLSearchParams();
      
      if (statsStartDate) params.append('startDate', statsStartDate);
      if (statsEndDate) params.append('endDate', statsEndDate);
      
      const response = await api.get(
        `/appointment/reports/compensation-statistics?${params.toString()}`
      );
      
      if (response.data.success) {
        setStatistics(response.data.data);
      }
    } catch (error: any) {
      const errorMsg = getErrorMessage(error, 'İstatistikler yüklenemedi');
      showError(errorMsg);
      console.error('Error fetching statistics:', error);
    }
  };

  const handleCancelledSearch = () => {
    fetchCancelledAppointments();
  };

  const handleCreditsSearch = () => {
    fetchCompensationCredits();
    fetchStatistics();
  };

  const exportToCSV = (data: any[], filename: string) => {
    if (data.length === 0) {
      showWarning('Dışa aktarılacak veri bulunamadı');
      return;
    }

    const headers = Object.keys(data[0]);
    const csvContent = [
      headers.join(','),
      ...data.map(row => 
        headers.map(header => {
          const value = row[header];
          if (value === null || value === undefined) return '';
          if (typeof value === 'string' && value.includes(',')) {
            return `"${value}"`;
          }
          return value;
        }).join(',')
      )
    ].join('\n');

    const blob = new Blob(['\ufeff' + csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = `${filename}_${new Date().toISOString().split('T')[0]}.csv`;
    link.click();
  };

  const exportCancelledAppointments = () => {
    const exportData = filteredCancelledAppointments.map(apt => ({
      'Randevu ID': apt.appointmentId,
      'Randevu Tarihi': new Date(apt.appointmentDate).toLocaleString('tr-TR'),
      'Süre (dk)': apt.durationMinutes,
      'Müşteri': apt.customerName,
      'Eğitmen': apt.trainerName,
      'Salon': apt.roomName,
      'İptal Tarihi': new Date(apt.cancelledAt).toLocaleString('tr-TR'),
      'İptal Eden': apt.cancelledByUser,
      'Telafi Kredisi': apt.hasCompensationCredit ? 'Evet' : 'Hayır',
      'Kredi Durumu': apt.compensationCreditUsed ? 'Kullanıldı' : apt.compensationCreditExpired ? 'Süresi Doldu' : 'Aktif'
    }));
    
    exportToCSV(exportData, 'iptal_edilen_randevular');
  };

  const exportCompensationCredits = () => {
    const allCredits = [
      ...creditsGrouped.activeCredits,
      ...creditsGrouped.usedCredits,
      ...creditsGrouped.expiredCredits
    ];
    
    const exportData = allCredits.map(credit => ({
      'Kredi ID': credit.id,
      'Müşteri': credit.customerName,
      'Kaynak Randevu Tarihi': new Date(credit.missedAppointmentDate).toLocaleString('tr-TR'),
      'Eğitmen': credit.missedAppointmentTrainer,
      'Salon': credit.missedAppointmentRoom,
      'Süre (dk)': credit.durationMinutes,
      'Oluşturulma': new Date(credit.createdAt).toLocaleString('tr-TR'),
      'Son Kullanma': new Date(credit.expiresAt).toLocaleString('tr-TR'),
      'Durum': credit.isUsed ? 'Kullanıldı' : credit.isExpired ? 'Süresi Doldu' : 'Aktif',
      'Kullanım Tarihi': credit.usedAt ? new Date(credit.usedAt).toLocaleString('tr-TR') : '-'
    }));
    
    exportToCSV(exportData, 'telafi_kredileri');
  };

  const filteredCustomers = customers.filter(customer => {
    const fullName = `${customer.firstName} ${customer.lastName}`.toLowerCase();
    return fullName.includes(cancelledFilterCustomer.toLowerCase());
  });

  const filteredTrainers = trainers.filter(trainer => {
    const fullName = `${trainer.firstName} ${trainer.lastName}`.toLowerCase();
    return fullName.includes(cancelledFilterTrainer.toLowerCase());
  });

  const filteredCancelledAppointments = cancelledAppointments.filter(apt => {
    if (cancelledFilterCustomer && !apt.customerName.toLowerCase().includes(cancelledFilterCustomer.toLowerCase())) {
      return false;
    }
    if (cancelledFilterTrainer && !apt.trainerName.toLowerCase().includes(cancelledFilterTrainer.toLowerCase())) {
      return false;
    }
    return true;
  });

  const handleCustomerSelect = (customer: Customer) => {
    setCancelledFilterCustomer(`${customer.firstName} ${customer.lastName}`);
    setShowCustomerSuggestions(false);
  };

  const handleTrainerSelect = (trainer: Trainer) => {
    setCancelledFilterTrainer(`${trainer.firstName} ${trainer.lastName}`);
    setShowTrainerSuggestions(false);
  };

  const handleCreditsCustomerSelect = (customer: Customer) => {
    setCreditsFilterCustomer(`${customer.firstName} ${customer.lastName}`);
    setSelectedCustomerId(customer.id);
    setShowCreditsCustomerSuggestions(false);
  };

  const filteredCreditsCustomers = customers.filter(customer => {
    const fullName = `${customer.firstName} ${customer.lastName}`.toLowerCase();
    return fullName.includes(creditsFilterCustomer.toLowerCase());
  });

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString('tr-TR', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const formatDuration = (minutes: number) => {
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    if (hours > 0) {
      return `${hours} saat ${mins > 0 ? mins + ' dk' : ''}`;
    }
    return `${mins} dk`;
  };

  return (
    <div className="compensation-reports-container">
      <div className="reports-header">
        <h1>Telafi ve İptal Raporları</h1>
        <p className="reports-subtitle">
          İptal edilen randevuları ve telafi kredilerini görüntüleyin ve analiz edin
        </p>
      </div>

      <div className="tabs">
        <button
          className={`tab ${activeTab === 'cancelled' ? 'active' : ''}`}
          onClick={() => setActiveTab('cancelled')}
        >
          İptal Edilen Randevular
        </button>
        <button
          className={`tab ${activeTab === 'credits' ? 'active' : ''}`}
          onClick={() => setActiveTab('credits')}
        >
          Telafi Kredileri
        </button>
      </div>

      {loading && <LoadingSpinner />}

      {activeTab === 'cancelled' && (
        <div className="cancelled-appointments-section">
          <div className="filters-section">
            <h3>Filtreler</h3>
            <div className="filters-grid">
              <div className="filter-group">
                <label>Başlangıç Tarihi</label>
                <input
                  type="date"
                  value={cancelledStartDate}
                  onChange={(e) => setCancelledStartDate(e.target.value)}
                />
              </div>
              <div className="filter-group">
                <label>Bitiş Tarihi</label>
                <input
                  type="date"
                  value={cancelledEndDate}
                  onChange={(e) => setCancelledEndDate(e.target.value)}
                />
              </div>
              <div className="filter-group autocomplete-wrapper">
                <label>Müşteri Ara</label>
                <input
                  type="text"
                  placeholder="Müşteri adı..."
                  value={cancelledFilterCustomer}
                  onChange={(e) => {
                    setCancelledFilterCustomer(e.target.value);
                    setShowCustomerSuggestions(true);
                  }}
                  onFocus={() => setShowCustomerSuggestions(true)}
                  onBlur={() => setTimeout(() => setShowCustomerSuggestions(false), 200)}
                />
                {showCustomerSuggestions && cancelledFilterCustomer && filteredCustomers.length > 0 && (
                  <div className="autocomplete-suggestions">
                    {filteredCustomers.slice(0, 10).map((customer) => (
                      <div
                        key={customer.id}
                        className="suggestion-item"
                        onClick={() => handleCustomerSelect(customer)}
                      >
                        {customer.firstName} {customer.lastName}
                      </div>
                    ))}
                  </div>
                )}
              </div>
              <div className="filter-group autocomplete-wrapper">
                <label>Eğitmen Ara</label>
                <input
                  type="text"
                  placeholder="Eğitmen adı..."
                  value={cancelledFilterTrainer}
                  onChange={(e) => {
                    setCancelledFilterTrainer(e.target.value);
                    setShowTrainerSuggestions(true);
                  }}
                  onFocus={() => setShowTrainerSuggestions(true)}
                  onBlur={() => setTimeout(() => setShowTrainerSuggestions(false), 200)}
                />
                {showTrainerSuggestions && cancelledFilterTrainer && filteredTrainers.length > 0 && (
                  <div className="autocomplete-suggestions">
                    {filteredTrainers.slice(0, 10).map((trainer) => (
                      <div
                        key={trainer.id}
                        className="suggestion-item"
                        onClick={() => handleTrainerSelect(trainer)}
                      >
                        {trainer.firstName} {trainer.lastName}
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </div>
            <div className="filter-actions">
              <button className="btn-primary" onClick={handleCancelledSearch}>
                Ara
              </button>
              <button className="btn-secondary" onClick={exportCancelledAppointments}>
                CSV Olarak İndir
              </button>
            </div>
          </div>

          <div className="results-section">
            <h3>İptal Edilen Randevular ({filteredCancelledAppointments.length})</h3>
            {filteredCancelledAppointments.length === 0 ? (
              <p className="no-data">İptal edilen randevu bulunamadı</p>
            ) : (
              <div className="table-container">
                <table className="data-table">
                  <thead>
                    <tr>
                      <th>Randevu Tarihi</th>
                      <th>Müşteri</th>
                      <th>Eğitmen</th>
                      <th>Salon</th>
                      <th>Süre</th>
                      <th>İptal Tarihi</th>
                      <th>İptal Eden</th>
                      <th>Telafi Kredisi</th>
                    </tr>
                  </thead>
                  <tbody>
                    {filteredCancelledAppointments.map((apt) => (
                      <tr key={apt.appointmentId}>
                        <td>{formatDate(apt.appointmentDate)}</td>
                        <td>{apt.customerName}</td>
                        <td>{apt.trainerName}</td>
                        <td>{apt.roomName}</td>
                        <td>{formatDuration(apt.durationMinutes)}</td>
                        <td>{formatDate(apt.cancelledAt)}</td>
                        <td>{apt.cancelledByUser}</td>
                        <td>
                          {apt.hasCompensationCredit ? (
                            <span className={`credit-status ${
                              apt.compensationCreditUsed ? 'used' : 
                              apt.compensationCreditExpired ? 'expired' : 'active'
                            }`}>
                              {apt.compensationCreditUsed ? 'Kullanıldı' : 
                               apt.compensationCreditExpired ? 'Süresi Doldu' : 'Aktif'}
                            </span>
                          ) : (
                            <span className="credit-status none">Yok</span>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        </div>
      )}

      {activeTab === 'credits' && (
        <div className="compensation-credits-section">
          <div className="filters-section">
            <h3>Filtreler</h3>
            <div className="filters-grid">
              <div className="filter-group autocomplete-wrapper">
                <label>Müşteri Ara</label>
                <input
                  type="text"
                  placeholder="Müşteri adı ve soyadı..."
                  value={creditsFilterCustomer}
                  onChange={(e) => {
                    setCreditsFilterCustomer(e.target.value);
                    setSelectedCustomerId(null); // Clear selection when typing
                    setShowCreditsCustomerSuggestions(true);
                  }}
                  onFocus={() => setShowCreditsCustomerSuggestions(true)}
                  onBlur={() => setTimeout(() => setShowCreditsCustomerSuggestions(false), 200)}
                />
                {showCreditsCustomerSuggestions && creditsFilterCustomer && filteredCreditsCustomers.length > 0 && (
                  <div className="autocomplete-suggestions">
                    {filteredCreditsCustomers.slice(0, 10).map((customer) => (
                      <div
                        key={customer.id}
                        className="suggestion-item"
                        onClick={() => handleCreditsCustomerSelect(customer)}
                      >
                        {customer.firstName} {customer.lastName}
                      </div>
                    ))}
                  </div>
                )}
              </div>
              <div className="filter-group">
                <label>İstatistik Başlangıç</label>
                <input
                  type="date"
                  value={statsStartDate}
                  onChange={(e) => setStatsStartDate(e.target.value)}
                />
              </div>
              <div className="filter-group">
                <label>İstatistik Bitiş</label>
                <input
                  type="date"
                  value={statsEndDate}
                  onChange={(e) => setStatsEndDate(e.target.value)}
                />
              </div>
            </div>
            <div className="filter-actions">
              <button className="btn-primary" onClick={handleCreditsSearch}>
                Ara
              </button>
              <button className="btn-secondary" onClick={exportCompensationCredits}>
                CSV Olarak İndir
              </button>
            </div>
          </div>

          {statistics && (
            <div className="statistics-section">
              <h3>Telafi Kredisi İstatistikleri</h3>
              <div className="stats-grid">
                <div className="stat-card">
                  <div className="stat-value">{statistics.totalCreated}</div>
                  <div className="stat-label">Toplam Oluşturulan</div>
                  <div className="stat-hours">{statistics.totalCreatedHours} saat</div>
                </div>
                <div className="stat-card active">
                  <div className="stat-value">{statistics.totalActive}</div>
                  <div className="stat-label">Aktif</div>
                  <div className="stat-hours">{statistics.totalActiveHours} saat</div>
                </div>
                <div className="stat-card used">
                  <div className="stat-value">{statistics.totalUsed}</div>
                  <div className="stat-label">Kullanılan</div>
                  <div className="stat-hours">{statistics.totalUsedHours} saat</div>
                </div>
                <div className="stat-card expired">
                  <div className="stat-value">{statistics.totalExpired}</div>
                  <div className="stat-label">Süresi Dolan</div>
                  <div className="stat-hours">{statistics.totalExpiredHours} saat</div>
                </div>
                <div className="stat-card">
                  <div className="stat-value">{statistics.usageRate.toFixed(1)}%</div>
                  <div className="stat-label">Kullanım Oranı</div>
                </div>
                <div className="stat-card">
                  <div className="stat-value">{statistics.expirationRate.toFixed(1)}%</div>
                  <div className="stat-label">Süre Dolma Oranı</div>
                </div>
              </div>
            </div>
          )}

          <div className="credits-groups">
            <div className="credit-group">
              <h3>Aktif Krediler ({creditsGrouped.activeCredits.length})</h3>
              {creditsGrouped.activeCredits.length === 0 ? (
                <p className="no-data">Aktif kredi bulunamadı</p>
              ) : (
                <div className="credits-list">
                  {creditsGrouped.activeCredits.map((credit) => (
                    <div key={credit.id} className="credit-card active">
                      <div className="credit-header">
                        <span className="credit-id">#{credit.id}</span>
                        <span className="credit-customer">{credit.customerName}</span>
                      </div>
                      <div className="credit-details">
                        <div className="detail-row">
                          <span className="label">Kaynak Randevu:</span>
                          <span>{formatDate(credit.missedAppointmentDate)}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Eğitmen:</span>
                          <span>{credit.missedAppointmentTrainer}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Salon:</span>
                          <span>{credit.missedAppointmentRoom}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Süre:</span>
                          <span>{formatDuration(credit.durationMinutes)}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Son Kullanma:</span>
                          <span>{formatDate(credit.expiresAt)}</span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <div className="credit-group">
              <h3>Kullanılan Krediler ({creditsGrouped.usedCredits.length})</h3>
              {creditsGrouped.usedCredits.length === 0 ? (
                <p className="no-data">Kullanılan kredi bulunamadı</p>
              ) : (
                <div className="credits-list">
                  {creditsGrouped.usedCredits.map((credit) => (
                    <div key={credit.id} className="credit-card used">
                      <div className="credit-header">
                        <span className="credit-id">#{credit.id}</span>
                        <span className="credit-customer">{credit.customerName}</span>
                      </div>
                      <div className="credit-details">
                        <div className="detail-row">
                          <span className="label">Kaynak Randevu:</span>
                          <span>{formatDate(credit.missedAppointmentDate)}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Kullanım Tarihi:</span>
                          <span>{credit.usedAt ? formatDate(credit.usedAt) : '-'}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Süre:</span>
                          <span>{formatDuration(credit.durationMinutes)}</span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <div className="credit-group">
              <h3>Süresi Dolan Krediler ({creditsGrouped.expiredCredits.length})</h3>
              {creditsGrouped.expiredCredits.length === 0 ? (
                <p className="no-data">Süresi dolan kredi bulunamadı</p>
              ) : (
                <div className="credits-list">
                  {creditsGrouped.expiredCredits.map((credit) => (
                    <div key={credit.id} className="credit-card expired">
                      <div className="credit-header">
                        <span className="credit-id">#{credit.id}</span>
                        <span className="credit-customer">{credit.customerName}</span>
                      </div>
                      <div className="credit-details">
                        <div className="detail-row">
                          <span className="label">Kaynak Randevu:</span>
                          <span>{formatDate(credit.missedAppointmentDate)}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Son Kullanma:</span>
                          <span>{formatDate(credit.expiresAt)}</span>
                        </div>
                        <div className="detail-row">
                          <span className="label">Süre:</span>
                          <span>{formatDuration(credit.durationMinutes)}</span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default CompensationReports;
