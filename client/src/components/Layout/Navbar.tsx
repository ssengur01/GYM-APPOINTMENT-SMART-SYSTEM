import React from 'react';
import { useAuth } from '../../contexts/AuthContext';
import { UserRole } from '../../contexts/AuthContext';
import { useTranslation } from 'react-i18next';
import './Navbar.css';

interface NavbarProps {
  onMenuClick: () => void;
}

const Navbar: React.FC<NavbarProps> = ({ onMenuClick }) => {
  const { user, logout } = useAuth();
  const { t } = useTranslation();

  const handleLogout = () => {
    logout();
    window.location.href = '/login';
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

  return (
    <nav className="navbar">
      <div className="navbar-left">
        <button className="menu-toggle" onClick={onMenuClick} aria-label="Toggle menu">
          <span className="hamburger-line"></span>
          <span className="hamburger-line"></span>
          <span className="hamburger-line"></span>
        </button>
        <div className="navbar-brand">
          <h1>{t('app.title')}</h1>
        </div>
      </div>
      
      <div className="navbar-info">
        {user?.tenantName && user.role !== UserRole.SuperAdmin && (
          <div className="tenant-info">
            <span className="tenant-label">Stüdyo:</span>
            <span className="tenant-name">{user.tenantName}</span>
          </div>
        )}
        
        <div className="user-info">
          <span className="user-email">{user?.email}</span>
          <span className="user-role">{getRoleDisplay(user?.role)}</span>
        </div>
        
        <button className="logout-button" onClick={handleLogout}>
          {t('auth.logout')}
        </button>
      </div>
    </nav>
  );
};

export default Navbar;
