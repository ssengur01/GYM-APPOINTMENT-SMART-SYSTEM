import React from 'react';
import { NavLink } from 'react-router-dom';
import { useAuth, UserRole } from '../../contexts/AuthContext';
import { useTranslation } from 'react-i18next';
import './Sidebar.css';

interface MenuItem {
  path: string;
  label: string;
  roles: number[];
}

interface SidebarProps {
  isOpen: boolean;
  onClose: () => void;
}

const Sidebar: React.FC<SidebarProps> = ({ isOpen, onClose }) => {
  const { user } = useAuth();
  const { t } = useTranslation();

  const menuItems: MenuItem[] = [
    {
      path: '/dashboard',
      label: t('nav.dashboard'),
      roles: [UserRole.SuperAdmin, UserRole.StudioAdmin, UserRole.Trainer, UserRole.Customer],
    },
    // SuperAdmin - Sadece tenant yönetimi ve platform ayarları
    {
      path: '/tenants',
      label: t('nav.tenants'),
      roles: [UserRole.SuperAdmin],
    },
    // StudioAdmin - Tüm tanımlar ve yönetim
    {
      path: '/trainers',
      label: t('nav.trainers'),
      roles: [UserRole.StudioAdmin],
    },
    {
      path: '/customers',
      label: t('nav.customers'),
      roles: [UserRole.StudioAdmin],
    },
    {
      path: '/rooms',
      label: t('nav.rooms'),
      roles: [UserRole.StudioAdmin],
    },
    {
      path: '/shifts',
      label: t('nav.shifts'),
      roles: [UserRole.StudioAdmin],
    },
    {
      path: '/holidays',
      label: t('nav.holidays'),
      roles: [UserRole.StudioAdmin],
    },
    {
      path: '/packages',
      label: t('nav.packages'),
      roles: [UserRole.StudioAdmin], // Sadece admin paketleri yönetir
    },
    // Takvim - Sadece StudioAdmin
    {
      path: '/calendar',
      label: t('nav.calendar'),
      roles: [UserRole.StudioAdmin],
    },
    // Trainer için özel sayfalar
    {
      path: '/my-appointments',
      label: 'Randevularım',
      roles: [UserRole.Trainer],
    },
    {
      path: '/my-shifts',
      label: 'Vardiyalarım',
      roles: [UserRole.Trainer],
    },
    // Müşteri için özel sayfa
    {
      path: '/my-appointments',
      label: 'Randevularım ve Paketlerim',
      roles: [UserRole.Customer],
    },
    // Raporlar - Sadece StudioAdmin
    {
      path: '/reports',
      label: t('nav.reports'),
      roles: [UserRole.StudioAdmin],
    },
    // Email Ayarları - Geçici olarak devre dışı (müşteri talebi)
    // {
    //   path: '/email-settings',
    //   label: 'Email Ayarları',
    //   roles: [UserRole.StudioAdmin],
    // },
    // Email Şablonu - Geçici olarak devre dışı (müşteri talebi)
    // {
    //   path: '/email-template',
    //   label: 'Email Şablonu',
    //   roles: [UserRole.StudioAdmin],
    // },
    // Email Geçmişi - Geçici olarak devre dışı (müşteri talebi)
    // {
    //   path: '/email-history',
    //   label: 'Email Geçmişi',
    //   roles: [UserRole.StudioAdmin],
    // },
  ];

  const filteredMenuItems = menuItems.filter((item) => {
    if (user?.role === undefined) return false;
    return item.roles.includes(user.role);
  });

  return (
    <aside className={`sidebar ${isOpen ? 'open' : ''}`}>
      <nav className="sidebar-nav">
        {filteredMenuItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}
            onClick={onClose}
          >
            {item.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  );
};

export default Sidebar;
