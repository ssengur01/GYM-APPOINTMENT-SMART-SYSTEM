import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import './CustomerAnalytics.css';

interface CustomerReport {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  level: string;
  isActive: boolean;
  hasActivePackage: boolean;
  totalAppointments: number;
  completedAppointments: number;
}

interface SeviyeAnalytics {
  seviye: number;
  seviyeText: string;
  totalCustomers: number;
  activeCustomers: number;
  inactiveCustomers: number;
  customersWithActivePackage: number;
  totalAppointments: number;
  completedAppointments: number;
  averageAppointmentsPerCustomer: number;
  customers: CustomerReport[];
}

interface Customer {
  id: number;
  firstName: string;
  lastName: string;
}

interface CustomerPackage {
  id: number;
  packageName: string;
  weeklyLessonCount: number;
  startDate: string;
  endDate: string;
  isActive: boolean;
  totalAppointments: number;
  completedAppointments: number;
  remainingWeeks: number;
}

const CustomerAnalytics: React.FC = () => {
  const { t } = useTranslation();
  const [analyticsData, setAnalyticsData] = useState<SeviyeAnalytics[]>([]);
  const [selectedSeviye, setSelectedSeviye] = useState<number | null>(null);
  const [expandedSeviye, setExpandedSeviye] = useState<number | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  
  // Customer package reports state
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [selectedCustomer, setSelectedCustomer] = useState<string>('');
  const [selectedCustomerId, setSelectedCustomerId] = useState<number | null>(null);
  const [showCustomerSuggestions, setShowCustomerSuggestions] = useState(false);
  const [customerPackages, setCustomerPackages] = useState<CustomerPackage[]>([]);
  const [loadingPackages, setLoadingPackages] = useState(false);

  useEffect(() => {
    loadAnalytics();
    loadCustomers();
  }, []);

  const loadCustomers = async () => {
    try {
      const response = await api.get('/customer');
      setCustomers(response.data);
    } catch (error) {
      console.error('Error loading customers:', error);
    }
  };

  const loadCustomerPackages = async (customerId: number) => {
    setLoadingPackages(true);
    try {
      const response = await api.get(`/educationpackage/customer/${customerId}/history`);
      setCustomerPackages(response.data);
    } catch (error) {
      console.error('Error loading customer packages:', error);
      setCustomerPackages([]);
    } finally {
      setLoadingPackages(false);
    }
  };

  const handleCustomerSelect = (customer: Customer) => {
    setSelectedCustomer(`${customer.firstName} ${customer.lastName}`);
    setSelectedCustomerId(customer.id);
    setShowCustomerSuggestions(false);
    loadCustomerPackages(customer.id);
  };

  const filteredCustomers = customers.filter(customer => {
    const fullName = `${customer.firstName} ${customer.lastName}`.toLowerCase();
    return fullName.includes(selectedCustomer.toLowerCase());
  });

  const loadAnalytics = async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await api.get('/customer/reports/analytics');
      setAnalyticsData(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || t('reports.loadError'));
    } finally {
      setLoading(false);
    }
  };

  const getSeviyeLabel = (seviye: number) => {
    switch (seviye) {
      case 0:
        return t('customers.levelBaslangic');
      case 1:
        return t('customers.levelOrta');
      case 2:
        return t('customers.levelGelismis');
      default:
        return seviye.toString();
    }
  };

  const getSeviyeColor = (seviye: number) => {
    switch (seviye) {
      case 0:
        return '#17a2b8'; // Başlangıç - Info blue
      case 1:
        return '#ffc107'; // Orta - Warning yellow
      case 2:
        return '#28a745'; // Gelişmiş - Success green
      default:
        return '#6c757d';
    }
  };

  const toggleExpanded = (seviye: number) => {
    setExpandedSeviye(expandedSeviye === seviye ? null : seviye);
  };

  const filteredData = selectedSeviye !== null
    ? analyticsData.filter(a => a.seviye === selectedSeviye)
    : analyticsData;

  return (
    <div className="customer-analytics-container">
      <h1>{t('reports.customerAnalytics')}</h1>

      <div className="analytics-controls">
        <div className="control-group">
          <label>{t('reports.filterBySeviye')}</label>
          <select
            value={selectedSeviye !== null ? selectedSeviye : ''}
            onChange={(e) => setSelectedSeviye(e.target.value ? Number(e.target.value) : null)}
          >
            <option value="">{t('reports.allLevels')}</option>
            <option value="0">{t('customers.levelBaslangic')}</option>
            <option value="1">{t('customers.levelOrta')}</option>
            <option value="2">{t('customers.levelGelismis')}</option>
          </select>
        </div>

        <div className="control-group autocomplete-wrapper">
          <label>Müşteri Paket Raporları</label>
          <input
            type="text"
            placeholder="Müşteri adı ve soyadı..."
            value={selectedCustomer}
            onChange={(e) => {
              setSelectedCustomer(e.target.value);
              setSelectedCustomerId(null);
              setCustomerPackages([]);
              setShowCustomerSuggestions(true);
            }}
            onFocus={() => setShowCustomerSuggestions(true)}
            onBlur={() => setTimeout(() => setShowCustomerSuggestions(false), 200)}
          />
          {showCustomerSuggestions && selectedCustomer && filteredCustomers.length > 0 && (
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
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Customer Package Reports Section */}
      {selectedCustomerId && (
        <div className="customer-package-reports">
          <h2>Müşteri Paket Raporu: {selectedCustomer}</h2>
          {loadingPackages ? (
            <div className="loading">Yükleniyor...</div>
          ) : customerPackages.length === 0 ? (
            <div className="no-data">Bu müşteriye ait paket bulunamadı</div>
          ) : (
            <>
              <div className="package-summary-cards">
                <div className="summary-card">
                  <div className="summary-value">{customerPackages.length || 0}</div>
                  <div className="summary-label">Toplam Paket</div>
                </div>
                <div className="summary-card active">
                  <div className="summary-value">{customerPackages.filter(p => p.isActive).length || 0}</div>
                  <div className="summary-label">Aktif Paket</div>
                </div>
                <div className="summary-card">
                  <div className="summary-value">
                    {customerPackages.reduce((sum, p) => sum + (p.totalAppointments || 0), 0)}
                  </div>
                  <div className="summary-label">Toplam Randevu</div>
                </div>
                <div className="summary-card completed">
                  <div className="summary-value">
                    {customerPackages.reduce((sum, p) => sum + (p.completedAppointments || 0), 0)}
                  </div>
                  <div className="summary-label">Tamamlanan</div>
                </div>
              </div>

              <div className="packages-chart-section">
                <h3>Paket Detayları</h3>
                <div className="packages-list">
                  {customerPackages.map((pkg) => {
                    const totalAppts = pkg.totalAppointments || 0;
                    const completedAppts = pkg.completedAppointments || 0;
                    const completionRate = totalAppts > 0 
                      ? (completedAppts / totalAppts) * 100 
                      : 0;
                    const daysRemaining = Math.ceil(
                      (new Date(pkg.endDate).getTime() - new Date().getTime()) / (1000 * 60 * 60 * 24)
                    );

                    return (
                      <div key={pkg.id} className={`package-detail-card ${pkg.isActive ? 'active' : 'inactive'}`}>
                        <div className="package-detail-header">
                          <h4>{pkg.packageName}</h4>
                          {pkg.isActive && <span className="active-badge">Aktif</span>}
                        </div>
                        
                        <div className="package-info-grid">
                          <div className="info-item">
                            <span className="info-label">Haftalık Ders:</span>
                            <span className="info-value">{pkg.weeklyLessonCount || 0} ders</span>
                          </div>
                          <div className="info-item">
                            <span className="info-label">Başlangıç:</span>
                            <span className="info-value">{pkg.startDate ? new Date(pkg.startDate).toLocaleDateString('tr-TR') : 'Belirtilmemiş'}</span>
                          </div>
                          <div className="info-item">
                            <span className="info-label">Bitiş:</span>
                            <span className="info-value">{pkg.endDate ? new Date(pkg.endDate).toLocaleDateString('tr-TR') : 'Belirtilmemiş'}</span>
                          </div>
                          {pkg.isActive && (
                            <div className="info-item">
                              <span className="info-label">Kalan Gün:</span>
                              <span className="info-value">{Math.max(0, daysRemaining || 0)} gün</span>
                            </div>
                          )}
                        </div>

                        <div className="progress-section">
                          <div className="progress-header">
                            <span>Randevu Tamamlanma</span>
                            <span className="progress-percentage">{isNaN(completionRate) ? 0 : completionRate.toFixed(0)}%</span>
                          </div>
                          <div className="progress-bar">
                            <div 
                              className="progress-fill" 
                              style={{ width: `${isNaN(completionRate) ? 0 : completionRate}%` }}
                            ></div>
                          </div>
                          <div className="progress-stats">
                            <span>{completedAppts} / {totalAppts} randevu</span>
                          </div>
                        </div>

                        <div className="appointment-chart">
                          <div className="chart-bar">
                            <div className="chart-label">Tamamlanan</div>
                            <div className="chart-bar-container">
                              <div 
                                className="chart-bar-fill completed" 
                                style={{ width: `${Math.max(0, (completedAppts / Math.max(totalAppts, 1)) * 100)}%` }}
                              >
                                {completedAppts}
                              </div>
                            </div>
                          </div>
                          <div className="chart-bar">
                            <div className="chart-label">Bekleyen</div>
                            <div className="chart-bar-container">
                              <div 
                                className="chart-bar-fill pending" 
                                style={{ width: `${Math.max(0, ((totalAppts - completedAppts) / Math.max(totalAppts, 1)) * 100)}%` }}
                              >
                                {totalAppts - completedAppts}
                              </div>
                            </div>
                          </div>
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>
            </>
          )}
        </div>
      )}

      {loading ? (
        <div className="loading">{t('common.loading')}</div>
      ) : (
        <>
          <div className="analytics-overview">
            {filteredData.map((analytics) => (
              <div
                key={analytics.seviye}
                className="analytics-card"
                style={{ borderTopColor: getSeviyeColor(analytics.seviye) }}
              >
                <div className="card-header">
                  <h2>{getSeviyeLabel(analytics.seviye)}</h2>
                  <div className="total-badge" style={{ backgroundColor: getSeviyeColor(analytics.seviye) }}>
                    {analytics.totalCustomers} {t('reports.totalCustomers')}
                  </div>
                </div>

                <div className="analytics-grid">
                  <div className="metric">
                    <div className="metric-label">{t('reports.activeCustomers')}</div>
                    <div className="metric-value active">{analytics.activeCustomers}</div>
                  </div>

                  <div className="metric">
                    <div className="metric-label">{t('reports.inactiveCustomers')}</div>
                    <div className="metric-value inactive">{analytics.inactiveCustomers}</div>
                  </div>

                  <div className="metric">
                    <div className="metric-label">{t('reports.customersWithPackage')}</div>
                    <div className="metric-value">{analytics.customersWithActivePackage}</div>
                  </div>

                  <div className="metric">
                    <div className="metric-label">{t('reports.totalAppointments')}</div>
                    <div className="metric-value">{analytics.totalAppointments}</div>
                  </div>

                  <div className="metric">
                    <div className="metric-label">{t('reports.completedAppointments')}</div>
                    <div className="metric-value">{analytics.completedAppointments}</div>
                  </div>

                  <div className="metric">
                    <div className="metric-label">{t('reports.avgAppointmentsPerCustomer')}</div>
                    <div className="metric-value">{analytics.averageAppointmentsPerCustomer.toFixed(1)}</div>
                  </div>
                </div>

                <button
                  className="view-details-btn"
                  onClick={() => toggleExpanded(analytics.seviye)}
                >
                  {expandedSeviye === analytics.seviye ? '▲' : '▼'} {t('reports.viewDetails')}
                </button>

                {expandedSeviye === analytics.seviye && (
                  <div className="customer-details">
                    <h3>{t('reports.customerDetails')}</h3>
                    {analytics.customers.length > 0 ? (
                      <table className="customers-table">
                        <thead>
                          <tr>
                            <th>{t('common.name')}</th>
                            <th>{t('common.email')}</th>
                            <th>{t('common.phone')}</th>
                            <th>{t('common.status')}</th>
                            <th>{t('reports.totalAppointments')}</th>
                            <th>{t('reports.completedAppointments')}</th>
                          </tr>
                        </thead>
                        <tbody>
                          {analytics.customers.map((customer) => (
                            <tr key={customer.id}>
                              <td>{customer.firstName} {customer.lastName}</td>
                              <td>{customer.email}</td>
                              <td>{customer.phoneNumber}</td>
                              <td>
                                <span className={`status-badge ${customer.isActive ? 'active' : 'inactive'}`}>
                                  {customer.isActive ? t('common.active') : t('common.inactive')}
                                </span>
                              </td>
                              <td>{customer.totalAppointments}</td>
                              <td>{customer.completedAppointments}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    ) : (
                      <div className="no-customers">{t('customers.noCustomers')}</div>
                    )}
                  </div>
                )}
              </div>
            ))}
          </div>

          {filteredData.length === 0 && (
            <div className="no-data">{t('reports.noData')}</div>
          )}
        </>
      )}
    </div>
  );
};

export default CustomerAnalytics;
