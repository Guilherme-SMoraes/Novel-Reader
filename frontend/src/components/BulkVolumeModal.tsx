import React, { useState, useRef } from 'react';
import { createPortal } from 'react-dom';
import type { WorkFormat } from '../types';
import { WorkTypeLabels } from '../types';
import { progressApi } from '../services/api';
import { useToast } from '../context/ToastContext';
import { useEscapeKey } from '../hooks/useEscapeKey';
import { useCtrlEnterSubmit } from '../hooks/useCtrlEnterSubmit';
import { getUnitLabel, isWatchable } from '../utils/formatLabels';
import { X, Layers } from 'lucide-react';

interface Props {
  isOpen: boolean;
  workId: string;
  currentFormat: WorkFormat;
  onClose: () => void;
  onUpdated: () => void;
}

export const BulkVolumeModal: React.FC<Props> = ({
  isOpen,
  workId,
  currentFormat,
  onClose,
  onUpdated,
}) => {
  const [startChapter, setStartChapter] = useState('1');
  const [endChapter, setEndChapter] = useState('');
  const [volume, setVolume] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const formRef = useRef<HTMLFormElement>(null);
  const { showToast } = useToast();

  useEscapeKey(onClose, isOpen && !loading);
  useCtrlEnterSubmit(() => formRef.current?.requestSubmit(), isOpen && !loading);

  if (!isOpen) return null;

  const unitLabel = getUnitLabel(currentFormat.workType);
  const volumeLabel = isWatchable(currentFormat.workType) ? 'Temporada' : 'Volume';

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    const startNum = parseInt(startChapter, 10);
    const endNum = parseInt(endChapter, 10);
    const volumeNum = volume.trim() ? parseInt(volume.trim(), 10) : null;

    if (isNaN(startNum) || startNum <= 0) {
      setError(`${unitLabel} inicial deve ser maior que zero.`);
      return;
    }

    if (isNaN(endNum) || endNum <= 0) {
      setError(`${unitLabel} final deve ser maior que zero.`);
      return;
    }

    if (endNum < startNum) {
      setError(`${unitLabel} final deve ser maior ou igual ao ${unitLabel.toLowerCase()} inicial.`);
      return;
    }

    if (volumeNum !== null && (isNaN(volumeNum) || volumeNum <= 0)) {
      setError(`${volumeLabel} deve ser maior que zero.`);
      return;
    }

    setLoading(true);
    try {
      const res = await progressApi.bulkUpdateVolume(workId, {
        workType: currentFormat.workType,
        startChapter: startNum,
        endChapter: endNum,
        volume: volumeNum,
      });

      if (res.updatedCount === 0) {
        showToast('Nenhum registro encontrado nesse intervalo.', 'info');
      } else if (volumeNum === null) {
        showToast(`${volumeLabel} removido de ${res.updatedCount} registro(s).`, 'success');
      } else {
        showToast(`${volumeLabel} ${volumeNum} definido para ${res.updatedCount} registro(s).`, 'success');
      }

      onUpdated();
      onClose();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : `Erro ao atualizar ${volumeLabel.toLowerCase()} em massa.`);
    } finally {
      setLoading(false);
    }
  };

  return createPortal(
    <div
      className="modal-overlay"
      onClick={(e) => {
        if (e.target === e.currentTarget && !loading) {
          onClose();
        }
      }}
      style={{ zIndex: 1100 }}
    >
      <div
        className="modal-card"
        style={{
          maxWidth: 460,
          width: '100%',
          display: 'flex',
          flexDirection: 'column',
          overflow: 'hidden',
        }}
      >
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            padding: '14px 20px',
            borderBottom: '1px solid #1e293b',
            background: '#162032',
          }}
        >
          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <Layers size={18} color="#8b5cf6" />
            <h2 style={{ fontSize: '1.05rem', fontWeight: 700, margin: 0, color: '#f8fafc' }}>
              Definir {volumeLabel} em Massa
            </h2>
            <span className="badge badge-novel" style={{ fontSize: '0.7rem' }}>
              {WorkTypeLabels[currentFormat.workType]}
            </span>
          </div>
          <button
            type="button"
            className="btn-icon"
            onClick={onClose}
            disabled={loading}
            title="Fechar"
            style={{ color: '#94a3b8' }}
          >
            <X size={16} />
          </button>
        </div>

        <form ref={formRef} onSubmit={handleSubmit} style={{ padding: '18px 20px', display: 'flex', flexDirection: 'column', gap: 14 }}>
          <p style={{ margin: 0, fontSize: '0.82rem', color: '#94a3b8', lineHeight: 1.45 }}>
            Atualiza o campo de {volumeLabel.toLowerCase()} em todos os registros já existentes cujo{' '}
            {unitLabel.toLowerCase()} esteja dentro do intervalo informado.
          </p>

          {error && (
            <div
              style={{
                background: 'rgba(239, 68, 68, 0.15)',
                border: '1px solid #ef4444',
                color: '#fca5a5',
                padding: '8px 12px',
                borderRadius: 6,
                fontSize: '0.85rem',
              }}
            >
              {error}
            </div>
          )}

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
            <div>
              <label style={{ fontSize: '0.78rem', color: 'var(--text-muted)', display: 'block', marginBottom: 4 }}>
                {unitLabel} Inicial *
              </label>
              <input
                type="number"
                min="1"
                required
                autoFocus
                className="input-text"
                value={startChapter}
                onChange={(e) => setStartChapter(e.target.value)}
                placeholder="Ex: 1"
                style={{ width: '100%' }}
              />
            </div>

            <div>
              <label style={{ fontSize: '0.78rem', color: 'var(--text-muted)', display: 'block', marginBottom: 4 }}>
                {unitLabel} Final *
              </label>
              <input
                type="number"
                min="1"
                required
                className="input-text"
                value={endChapter}
                onChange={(e) => setEndChapter(e.target.value)}
                placeholder={`Ex: ${currentFormat.totalChapter.chapter}`}
                style={{ width: '100%' }}
              />
            </div>
          </div>

          <div>
            <label style={{ fontSize: '0.78rem', color: 'var(--text-muted)', display: 'block', marginBottom: 4 }}>
              {volumeLabel} (deixe vazio para limpar)
            </label>
            <input
              type="number"
              min="1"
              className="input-text"
              value={volume}
              onChange={(e) => setVolume(e.target.value)}
              placeholder="Ex: 2"
              style={{ width: '100%' }}
            />
          </div>

          <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 10, marginTop: 6 }}>
            <button type="button" className="btn-secondary" onClick={onClose} disabled={loading}>
              Cancelar
            </button>
            <button type="submit" className="btn-primary" disabled={loading}>
              {loading ? 'Atualizando...' : 'Aplicar'}
            </button>
          </div>
        </form>
      </div>
    </div>,
    document.body
  );
};
