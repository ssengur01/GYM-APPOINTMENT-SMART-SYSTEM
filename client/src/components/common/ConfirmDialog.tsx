import React from 'react';
import { useTranslation } from 'react-i18next';
import './ConfirmDialog.css';

interface ConfirmDialogProps {
  isOpen: boolean;
  title: string;
  message: string;
  warning?: string;
  confirmText?: string;
  cancelText?: string;
  onConfirm: () => void;
  onCancel: () => void;
  confirmButtonClass?: string;
}

const ConfirmDialog: React.FC<ConfirmDialogProps> = ({
  isOpen,
  title,
  message,
  warning,
  confirmText,
  cancelText,
  onConfirm,
  onCancel,
  confirmButtonClass = 'btn-danger'
}) => {
  const { t } = useTranslation();

  if (!isOpen) return null;

  return (
    <div className="confirm-dialog-overlay" onClick={onCancel}>
      <div className="confirm-dialog-content" onClick={(e) => e.stopPropagation()}>
        <div className="confirm-dialog-header">
          <h3>{title}</h3>
        </div>
        
        <div className="confirm-dialog-body">
          <p className="confirm-message">{message}</p>
          {warning && (
            <div className="confirm-warning">
              <span className="warning-icon">⚠️</span>
              <span>{warning}</span>
            </div>
          )}
        </div>
        
        <div className="confirm-dialog-footer">
          <button 
            className="btn btn-secondary" 
            onClick={onCancel}
          >
            {cancelText || t('common.no')}
          </button>
          <button 
            className={`btn ${confirmButtonClass}`}
            onClick={() => {
              onConfirm();
              onCancel();
            }}
          >
            {confirmText || t('common.yes')}
          </button>
        </div>
      </div>
    </div>
  );
};

export default ConfirmDialog;
