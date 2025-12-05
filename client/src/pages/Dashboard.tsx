import React, { useState, useEffect } from 'react';
import { useAuth, UserRole } from '../contexts/AuthContext';
import { useNavigate } from 'react-router-dom';
import api from '../config/api';
import ExtendPackageModal from '../components/Packages/ExtendPackageModal';
import '../App.css';

interface DashboardStats {
  totalAppointments: number;
  completedAppointments: number;
  scheduledAppointments: number;
  activeCustomers: number;
  activeTrainers: number;
}

interface TenantStats {
  activeStudios: number;
  inactiveStudios: number;
}

interface ExpiringPackage {
  customerPackageId: number;
  customerId: number;
  customerName: string;
  phoneNumber: string;
  packageId: number;
  packageName: string;
  startDate: string;
  endDate: string;
  daysRemaining: number;
  remainingLessons: number;
  totalLessons: number;
}

const Dashboard: React.FC = () => {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [stats, setStats] = useState<DashboardStats>({
    totalAppointments: 0,
    completedAppointments: 0,
    scheduledAppointments: 0,
    activeCustomers: 0,
    activeTrainers: 0
  });
  const [expiringPackages, setExpiringPackages] = useState<ExpiringPackage[]>([]);
  const [tenantStats, setTenantStats] = useState<TenantStats>({
    activeStudios: 0,
    inactiveStudios: 0
  });
  const [loading, setLoading] = useState(false);
  const [confirmingPackageId, setConfirmingPackageId] = useState<number | null>(null);
  const [extendingPackage, setExtendingPackage] = useState<ExpiringPackage | null>(null);

  useEffect(() => {
    // Only load stats for non-customer roles
    if (user?.role !== UserRole.Customer) {
      loadDashboardStats();

      // Auto-refresh every 10 seconds
      const intervalId = setInterval(() => {
        loadDashboardStats();
      }, 10000); // 10000ms = 10 seconds

      // Cleanup interval on component unmount
      return () => clearInterval(intervalId);
    }
  }, [user?.role]);

  const loadDashboardStats = async () => {
    setLoading(true);
    try {
      // SuperAdmin: Load tenant stats
      if (user?.role === UserRole.SuperAdmin) {
        const tenantsRes = await api.get('/tenant');
        const tenants = tenantsRes.data;
        
        setTenantStats({
          activeStudios: tenants.filter((t: any) => t.isActive).length,
          inactiveStudios: tenants.filter((t: any) => !t.isActive).length
        });
        
        setLoading(false);
        return;
      }

      // Get current month date range
      const now = new Date();
      const startOfMonth = new Date(now.getFullYear(), now.getMonth(), 1);
      const endOfMonth = new Date(now.getFullYear(), now.getMonth() + 1, 0, 23, 59, 59);
      
      // Format dates as ISO strings for API
      const startDate = startOfMonth.toISOString();
      const endDate = endOfMonth.toISOString();

      // Fetch all data in parallel for better performance
      const [appointmentsRes, customersRes, trainersRes, expiringPackagesRes] = await Promise.all([
        api.get(`/appointment?startDate=${startDate}&endDate=${endDate}`),
        api.get('/customer'),
        api.get('/trainer'),
        api.get('/customer/expiring-packages?daysThreshold=7')
      ]);

      const appointments = appointmentsRes.data;

      // Debug: Log appointments to check status values
      console.log('📊 Dashboard - Total appointments:', appointments.length);
      if (appointments.length > 0) {
        console.log('📊 Dashboard - Sample appointment:', appointments[0]);
        console.log('📊 Dashboard - Status values:', appointments.map((a: any) => a.status));
      }

      // Calculate stats
      // Status enum values: 0=Scheduled, 1=Cancelled, 2=Completed, 3=NoShow
      const totalAppointments = appointments.length;
      const completedAppointments = appointments.filter((a: any) => a.status === 2).length;
      const scheduledAppointments = appointments.filter((a: any) => a.status === 0).length;
      const activeCustomers = customersRes.data.filter((c: any) => c.isActive).length;
      const activeTrainers = trainersRes.data.filter((t: any) => t.isActive).length;

      console.log('📊 Dashboard Stats:', {
        totalAppointments,
        completedAppointments,
        scheduledAppointments,
        activeCustomers,
        activeTrainers
      });

      setStats({
        totalAppointments,
        completedAppointments,
        scheduledAppointments,
        activeCustomers,
        activeTrainers
      });
      setExpiringPackages(expiringPackagesRes.data);
    } catch (error) {
      console.error('Error loading dashboard stats:', error);
      // Keep showing 0s on error - UI is already rendered
    } finally {
      setLoading(false);
    }
  };

  const getGreeting = () => {
    const hour = new Date().getHours();
    if (hour < 12) return 'Günaydın';
    if (hour < 18) return 'İyi günler';
    return 'İyi akşamlar';
  };

  const getRoleDisplay = (role?: number) => {
    switch (role) {
      case UserRole.SuperAdmin:
        return 'Süper Yönetici';
      case UserRole.StudioAdmin:
        return 'Stüdyo Yöneticisi';
      case UserRole.Trainer:
        return 'Eğitmen';
      case UserRole.Customer:
        return 'Müşteri';
      default:
        return 'Kullanıcı';
    }
  };

  const handleConfirmExpiration = async (customerPackageId: number, customerName: string, e: React.MouseEvent) => {
    e.stopPropagation(); // Prevent card click navigation

    if (!window.confirm(`${customerName} müşterisinin paketinin bittiğini onaylıyor musunuz?\n\nPaket pasif hale gelecek ve bu listeden kaldırılacaktır.`)) {
      return;
    }

    setConfirmingPackageId(customerPackageId);
    try {
      await api.post(`/customer/packages/${customerPackageId}/confirm-expiration`);
      
      // Remove from list
      setExpiringPackages(prev => prev.filter(pkg => pkg.customerPackageId !== customerPackageId));
      
      alert('Paket bitişi başarıyla onaylandı');
    } catch (err: any) {
      alert(err.response?.data?.message || 'Paket bitişi onaylanamadı');
    } finally {
      setConfirmingPackageId(null);
    }
  };

  const handleExtendPackage = (pkg: ExpiringPackage, e: React.MouseEvent) => {
    e.stopPropagation(); // Prevent card click navigation
    setExtendingPackage(pkg);
  };

  const handleExtendSuccess = (newEndDate: string) => {
    // Update the package in the list with new end date
    setExpiringPackages(prev => prev.map(pkg => {
      if (pkg.customerPackageId === extendingPackage?.customerPackageId) {
        const today = new Date();
        const endDate = new Date(newEndDate);
        const daysRemaining = Math.ceil((endDate.getTime() - today.getTime()) / (1000 * 60 * 60 * 24));
        
        return {
          ...pkg,
          endDate: newEndDate,
          daysRemaining: daysRemaining
        };
      }
      return pkg;
    }));
    
    setExtendingPackage(null);
    
    // Reload dashboard to get fresh data
    loadDashboardStats();
  };

  const getQuickActions = () => {
    const actions: Array<{ icon: string; label: string; path: string }> = [];

    // SuperAdmin - Sadece tenant yönetimi
    if (user?.role === UserRole.SuperAdmin) {
      actions.push(
        { icon: '🏢', label: 'Stüdyo Yönetimi', path: '/tenants' }
      );
    }

    // StudioAdmin - Tüm yönetim işlemleri
    if (user?.role === UserRole.StudioAdmin) {
      actions.push(
        { icon: '📅', label: 'Takvim', path: '/calendar' },
        { icon: '👥', label: 'Müşteriler', path: '/customers' },
        { icon: '🏋️', label: 'Eğitmenler', path: '/trainers' },
        { icon: '📦', label: 'Paketler', path: '/packages' },
        { icon: '🏠', label: 'Salonlar', path: '/rooms' },
        { icon: '⏰', label: 'Vardiyalar', path: '/shifts' },
        { icon: '🎉', label: 'Tatil Günleri', path: '/holidays' },
        { icon: '📊', label: 'Raporlar', path: '/reports' }
      );
    }

    // Trainer - Sadece kendi randevuları ve vardiyaları
    if (user?.role === UserRole.Trainer) {
      actions.push(
        { icon: '📅', label: 'Randevularım', path: '/my-appointments' },
        { icon: '⏰', label: 'Vardiyalarım', path: '/my-shifts' }
      );
    }

    // Customer - Sadece kendi randevuları ve paketleri
    if (user?.role === UserRole.Customer) {
      actions.push(
        { icon: '📅', label: 'Randevularım ve Paketlerim', path: '/my-appointments' }
      );
    }

    return actions;
  };

  return (
    <div className="dashboard-container">
      {/* Welcome Section */}
      <div className="page-header">
        <h1 className="page-title">
          {getGreeting()}, {user?.email?.split('@')[0]}! 👋
        </h1>
        <p className="page-subtitle">
          {getRoleDisplay(user?.role)} olarak giriş yaptınız
          {user?.tenantName && ` • ${user.tenantName}`}
        </p>
      </div>

      {/* Stats Grid - SuperAdmin: Show Studio Stats */}
      {user?.role === UserRole.SuperAdmin && (
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon success">
            <span>🏢</span>
          </div>
          <div className="stat-label">Aktif Stüdyo</div>
          <div className="stat-value">
            {loading ? '...' : tenantStats.activeStudios}
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon inactive">
            <span>🏢</span>
          </div>
          <div className="stat-label">Pasif Stüdyo</div>
          <div className="stat-value">
            {loading ? '...' : tenantStats.inactiveStudios}
          </div>
        </div>
      </div>
      )}

      {/* Stats Grid - StudioAdmin: Show Appointment Stats */}
      {user?.role === UserRole.StudioAdmin && (
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon primary">
            <span>📊</span>
          </div>
          <div className="stat-label">Toplam Randevu (Bu Ay)</div>
          <div className="stat-value">
            {loading ? '...' : stats.totalAppointments}
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon success">
            <span>✅</span>
          </div>
          <div className="stat-label">Tamamlanan</div>
          <div className="stat-value">
            {loading ? '...' : stats.completedAppointments}
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon warning">
            <span>⏳</span>
          </div>
          <div className="stat-label">Planlandı</div>
          <div className="stat-value">
            {loading ? '...' : stats.scheduledAppointments}
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon info">
            <span>👥</span>
          </div>
          <div className="stat-label">Aktif Müşteriler</div>
          <div className="stat-value">
            {loading ? '...' : stats.activeCustomers}
          </div>
        </div>
      </div>
      )}

      {/* Quick Actions */}
      <div className="card">
        <h2 style={{ marginBottom: '1.5rem' }}>Hızlı Erişim</h2>
        <div className="quick-actions">
          {getQuickActions().map((action, index) => (
            <div
              key={index}
              className="action-button"
              onClick={() => navigate(action.path)}
            >
              <div className="action-icon">{action.icon}</div>
              <div className="action-label">{action.label}</div>
            </div>
          ))}
        </div>
      </div>

      {/* Expiring Packages - Only for StudioAdmin */}
      {user?.role === UserRole.StudioAdmin && (
      <div className="card" style={{ marginTop: '2rem' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1rem' }}>
          <h2 style={{ margin: 0 }}>⚠️ Paketi Bitmek Üzere Olan Müşteriler</h2>
          <span style={{ 
            fontSize: '0.875rem', 
            color: 'var(--text-secondary)',
            backgroundColor: '#fff3cd',
            padding: '0.25rem 0.75rem',
            borderRadius: '4px',
            fontWeight: '500'
          }}>
            7 gün veya daha az
          </span>
        </div>
        {loading ? (
          <div style={{ color: 'var(--text-secondary)', textAlign: 'center', padding: '2rem' }}>
            <p>Yükleniyor...</p>
          </div>
        ) : expiringPackages.length === 0 ? (
          <div style={{ color: 'var(--text-secondary)', textAlign: 'center', padding: '2rem' }}>
            <p>✅ Harika! Yakın zamanda süresi dolacak paket bulunmuyor</p>
            <p style={{ fontSize: '0.875rem', marginTop: '0.5rem' }}>
              Tüm müşteri paketleri aktif durumda
            </p>
          </div>
        ) : (
          <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
            {expiringPackages.map((pkg) => {
              const endDate = new Date(pkg.endDate);
              const formattedEndDate = endDate.toLocaleDateString('tr-TR', {
                day: 'numeric',
                month: 'long',
                year: 'numeric'
              });

              const getDaysRemainingBadge = (days: number) => {
                let color = '#198754'; // green
                if (days <= 3) color = '#dc3545'; // red
                else if (days <= 5) color = '#ffc107'; // yellow
                
                return (
                  <span style={{
                    padding: '0.25rem 0.75rem',
                    borderRadius: '4px',
                    fontSize: '0.875rem',
                    fontWeight: '600',
                    backgroundColor: color + '20',
                    color: color
                  }}>
                    {days} gün kaldı
                  </span>
                );
              };

              const getLessonsRemainingBadge = (remaining: number, total: number) => {
                const percentage = (remaining / total) * 100;
                let color = '#198754'; // green
                if (percentage <= 20) color = '#dc3545'; // red
                else if (percentage <= 40) color = '#ffc107'; // yellow
                
                return (
                  <span style={{
                    padding: '0.25rem 0.75rem',
                    borderRadius: '4px',
                    fontSize: '0.875rem',
                    fontWeight: '600',
                    backgroundColor: color + '20',
                    color: color
                  }}>
                    {remaining}/{total} ders kaldı
                  </span>
                );
              };

              return (
                <div
                  key={pkg.customerPackageId}
                  style={{
                    padding: '1rem',
                    border: '1px solid var(--border-color)',
                    borderRadius: '8px',
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                    transition: 'all 0.2s',
                    cursor: 'pointer',
                    backgroundColor: pkg.daysRemaining <= 3 ? '#fff5f5' : 'white'
                  }}
                  onMouseEnter={(e) => {
                    e.currentTarget.style.boxShadow = '0 2px 8px rgba(0,0,0,0.1)';
                    e.currentTarget.style.transform = 'translateY(-2px)';
                  }}
                  onMouseLeave={(e) => {
                    e.currentTarget.style.boxShadow = 'none';
                    e.currentTarget.style.transform = 'translateY(0)';
                  }}
                  onClick={() => navigate(`/customers`)}
                >
                  <div style={{ flex: 1 }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginBottom: '0.5rem' }}>
                      <span style={{ fontSize: '1.5rem' }}>👤</span>
                      <strong style={{ fontSize: '1.1rem' }}>{pkg.customerName}</strong>
                    </div>
                    <div style={{ color: 'var(--text-secondary)', fontSize: '0.875rem', marginLeft: '2rem' }}>
                      <div>📦 Paket: {pkg.packageName}</div>
                      <div>📞 Telefon: {pkg.phoneNumber || 'Belirtilmemiş'}</div>
                      <div>📅 Bitiş Tarihi: {formattedEndDate}</div>
                    </div>
                  </div>
                  <div style={{ display: 'flex', flexDirection: 'column', gap: '0.5rem', alignItems: 'flex-end' }}>
                    {getDaysRemainingBadge(pkg.daysRemaining)}
                    {getLessonsRemainingBadge(pkg.remainingLessons, pkg.totalLessons)}
                    
                    {/* Paket uzatma butonu */}
                    <button
                      onClick={(e) => handleExtendPackage(pkg, e)}
                      style={{
                        marginTop: '0.5rem',
                        padding: '0.5rem 1rem',
                        backgroundColor: '#0d6efd',
                        color: 'white',
                        border: 'none',
                        borderRadius: '4px',
                        fontSize: '0.875rem',
                        fontWeight: '600',
                        cursor: 'pointer',
                        transition: 'all 0.2s',
                        whiteSpace: 'nowrap'
                      }}
                      onMouseEnter={(e) => {
                        e.currentTarget.style.backgroundColor = '#0b5ed7';
                      }}
                      onMouseLeave={(e) => {
                        e.currentTarget.style.backgroundColor = '#0d6efd';
                      }}
                    >
                      📅 Paketi Uzat
                    </button>
                    
                    {/* Onay butonu - sadece 0 gün kalanlar için */}
                    {pkg.daysRemaining === 0 && (
                      <button
                        onClick={(e) => handleConfirmExpiration(pkg.customerPackageId, pkg.customerName, e)}
                        disabled={confirmingPackageId === pkg.customerPackageId}
                        style={{
                          padding: '0.5rem 1rem',
                          backgroundColor: '#198754',
                          color: 'white',
                          border: 'none',
                          borderRadius: '4px',
                          fontSize: '0.875rem',
                          fontWeight: '600',
                          cursor: confirmingPackageId === pkg.customerPackageId ? 'not-allowed' : 'pointer',
                          opacity: confirmingPackageId === pkg.customerPackageId ? 0.6 : 1,
                          transition: 'all 0.2s',
                          whiteSpace: 'nowrap'
                        }}
                        onMouseEnter={(e) => {
                          if (confirmingPackageId !== pkg.customerPackageId) {
                            e.currentTarget.style.backgroundColor = '#157347';
                          }
                        }}
                        onMouseLeave={(e) => {
                          e.currentTarget.style.backgroundColor = '#198754';
                        }}
                      >
                        {confirmingPackageId === pkg.customerPackageId ? '⏳ Onaylanıyor...' : '✅ Evet, Bittiğini Onaylıyorum'}
                      </button>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>
      )}

      {/* Extend Package Modal */}
      {extendingPackage && (
        <ExtendPackageModal
          customerPackageId={extendingPackage.customerPackageId}
          customerName={extendingPackage.customerName}
          currentEndDate={extendingPackage.endDate}
          onClose={() => setExtendingPackage(null)}
          onSuccess={handleExtendSuccess}
        />
      )}
    </div>
  );
};

export default Dashboard;
