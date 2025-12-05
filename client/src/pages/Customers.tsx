import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import CustomerForm from '../components/Customers/CustomerForm';
import LoadingSpinner from '../components/common/LoadingSpinner';
import { showSuccess, showError, getErrorMessage } from '../utils/toast';
import './Customers.css';

interface Customer {
  id: number;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  email: string;
  level: number;
  isActive: boolean;
}

const Customers: React.FC = () => {
  const { t } = useTranslation();
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [filteredCustomers, setFilteredCustomers] = useState<Customer[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [editingCustomer, setEditingCustomer] = useState<Customer | null>(null);
  const [levelFilter, setLevelFilter] = useState<number | null>(null);
  const [sortBy, setSortBy] = useState<'name' | 'level'>('name');
  const [searchTerm, setSearchTerm] = useState('');

  useEffect(() => {
    loadCustomers();
  }, []);

  useEffect(() => {
    filterAndSortCustomers();
  }, [customers, levelFilter, sortBy, searchTerm]);

  const loadCustomers = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/customer');
      setCustomers(response.data);
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('customers.loadError'));
      setError(errorMsg);
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const filterAndSortCustomers = () => {
    let filtered = [...customers];

    // Apply search filter (case-insensitive)
    if (searchTerm.trim()) {
      const searchLower = searchTerm.toLowerCase().trim();
      filtered = filtered.filter((c) => {
        const fullName = `${c.firstName} ${c.lastName}`.toLowerCase();
        return fullName.includes(searchLower);
      });
    }

    // Apply level filter
    if (levelFilter !== null) {
      filtered = filtered.filter((c) => c.level === levelFilter);
    }

    // Apply sorting
    filtered.sort((a, b) => {
      if (sortBy === 'level') {
        return a.level - b.level;
      } else {
        const nameA = `${a.firstName} ${a.lastName}`.toLowerCase();
        const nameB = `${b.firstName} ${b.lastName}`.toLowerCase();
        return nameA.localeCompare(nameB);
      }
    });

    setFilteredCustomers(filtered);
  };

  const getLevelLabel = (level: number) => {
    switch (level) {
      case 0:
        return t('customers.levelBaslangic');
      case 1:
        return t('customers.levelOrta');
      case 2:
        return t('customers.levelGelismis');
      default:
        return '';
    }
  };

  const handleAdd = () => {
    setEditingCustomer(null);
    setShowForm(true);
  };

  const handleEdit = (customer: Customer) => {
    setEditingCustomer(customer);
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm(t('customers.deleteConfirm'))) {
      return;
    }

    try {
      setLoading(true);
      await api.delete(`/customer/${id}`);
      showSuccess(t('customers.deleteSuccess'));
      loadCustomers();
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('customers.deleteError'));
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const handleFormClose = () => {
    setShowForm(false);
    setEditingCustomer(null);
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingCustomer(null);
    loadCustomers();
  };

  if (loading) {
    return <LoadingSpinner fullScreen />;
  }

  return (
    <div className="customers-page">
      <div className="page-header">
        <h1>{t('customers.title')}</h1>
        <button className="btn btn-primary" onClick={handleAdd}>
          {t('customers.addCustomer')}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      <div className="filters">
        <div className="filter-group">
          <label>Ad Soyad Ara</label>
          <input
            type="text"
            placeholder="Müşteri adı veya soyadı yazın..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="search-input"
          />
        </div>

        <div className="filter-group">
          <label>{t('customers.filterByLevel')}</label>
          <select value={levelFilter ?? ''} onChange={(e) => setLevelFilter(e.target.value ? Number(e.target.value) : null)}>
            <option value="">{t('customers.allLevels')}</option>
            <option value="0">{t('customers.levelBaslangic')}</option>
            <option value="1">{t('customers.levelOrta')}</option>
            <option value="2">{t('customers.levelGelismis')}</option>
          </select>
        </div>

        <div className="filter-group">
          <label>Sırala</label>
          <select value={sortBy} onChange={(e) => setSortBy(e.target.value as 'name' | 'level')}>
            <option value="name">{t('common.name')}</option>
            <option value="level">{t('customers.level')}</option>
          </select>
        </div>
      </div>

      {filteredCustomers.length === 0 ? (
        <div className="empty-state">{t('customers.noCustomers')}</div>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>{t('common.firstName')}</th>
              <th>{t('common.lastName')}</th>
              <th>{t('common.email')}</th>
              <th>{t('common.phone')}</th>
              <th>{t('customers.level')}</th>
              <th>{t('common.status')}</th>
              <th>{t('common.actions')}</th>
            </tr>
          </thead>
          <tbody>
            {filteredCustomers.map((customer) => (
              <tr key={customer.id}>
                <td>{customer.firstName}</td>
                <td>{customer.lastName}</td>
                <td>{customer.email}</td>
                <td>{customer.phoneNumber}</td>
                <td>
                  <span className={`level-badge level-${customer.level}`}>
                    {getLevelLabel(customer.level)}
                  </span>
                </td>
                <td>
                  <span className={`status-badge ${customer.isActive ? 'active' : 'inactive'}`}>
                    {customer.isActive ? t('common.active') : t('common.inactive')}
                  </span>
                </td>
                <td>
                  <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(customer)}>
                    {t('common.edit')}
                  </button>
                  <button className="btn btn-sm btn-danger" onClick={() => handleDelete(customer.id)}>
                    {t('common.delete')}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {showForm && (
        <CustomerForm
          customer={editingCustomer}
          onClose={handleFormClose}
          onSuccess={handleFormSuccess}
        />
      )}
    </div>
  );
};

export default Customers;
