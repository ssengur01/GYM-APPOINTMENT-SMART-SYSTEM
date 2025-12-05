import React from 'react';
import { useTranslation } from 'react-i18next';
import './LoadingSpinner.css';

interface LoadingSpinnerProps {
  message?: string;
  fullScreen?: boolean;
}

const LoadingSpinner: React.FC<LoadingSpinnerProps> = ({ message, fullScreen = false }) => {
  const { t } = useTranslation();

  const content = (
    <div className="loading-spinner-content">
      <div className="spinner"></div>
      <p>{message || t('common.loading')}</p>
    </div>
  );

  if (fullScreen) {
    return <div className="loading-spinner-overlay">{content}</div>;
  }

  return <div className="loading-spinner">{content}</div>;
};

export default LoadingSpinner;
