import { useState, useEffect } from 'react';
import { accountAPI, transferAPI } from '../services/api';
import { useLanguage } from '../context/LanguageContext';
import { toast } from 'react-toastify';
import { FiSend, FiArrowUpRight, FiArrowDownLeft } from 'react-icons/fi';

export default function Transfer() {
  const [accounts, setAccounts] = useState([]);
  const [fromAccountId, setFromAccountId] = useState('');
  const [toIBAN, setToIBAN] = useState('');
  const [amount, setAmount] = useState('');
  const [description, setDescription] = useState('');
  const [loading, setLoading] = useState(false);
  const [recentTransfers, setRecentTransfers] = useState([]);
  const { t } = useLanguage();

  useEffect(() => {
    fetchAccounts();
    fetchRecentTransfers();
  }, []);

  const fetchAccounts = async () => {
    try {
      const res = await accountAPI.getAll();
      if (res.data.success) {
        setAccounts(res.data.data);
        if (res.data.data.length > 0) setFromAccountId(res.data.data[0].id.toString());
      }
    } catch (err) {
      toast.error(t('error'));
    }
  };

  const fetchRecentTransfers = async () => {
    try {
      const res = await transferAPI.getAll(10);
      if (res.data.success) {
        setRecentTransfers(res.data.data.filter(
          t => t.type === 'TransferOut' || t.type === 'TransferIn'
        ));
      }
    } catch (err) { /* ignore */ }
  };

  const handleTransfer = async (e) => {
    e.preventDefault();
    if (!fromAccountId || !toIBAN || !amount) {
      toast.error(t('error'));
      return;
    }
    setLoading(true);
    try {
      const res = await transferAPI.transfer(
        parseInt(fromAccountId), toIBAN, parseFloat(amount), description
      );
      if (res.data.success) {
        toast.success(t('success'));
        setToIBAN('');
        setAmount('');
        setDescription('');
        fetchAccounts();
        fetchRecentTransfers();
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    } finally {
      setLoading(false);
    }
  };

  const formatMoney = (amount) =>
    new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(amount);

  const formatDate = (dateStr) =>
    new Date(dateStr).toLocaleDateString('tr-TR', {
      day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit'
    });

  const selectedAccount = accounts.find(a => a.id.toString() === fromAccountId);

  return (
    <div className="transfer-page">
      <h1>{t('transferMoney')}</h1>

      <div className="transfer-grid">
        <div className="section-card">
          <h3><FiSend /> {t('sendMoney')}</h3>
          <form onSubmit={handleTransfer} className="transfer-form">
            <div className="form-group">
              <label>{t('fromAccount')}</label>
              <select value={fromAccountId} onChange={(e) => setFromAccountId(e.target.value)} required>
                {accounts.map((acc) => (
                  <option key={acc.id} value={acc.id}>
                    {acc.currency} - {acc.iban} ({formatMoney(acc.balance)})
                  </option>
                ))}
              </select>
              {selectedAccount && (
                <small className="balance-hint">{t('available')}: {formatMoney(selectedAccount.balance)}</small>
              )}
            </div>

            <div className="form-group">
              <label>{t('recipientIBAN')}</label>
              <input
                type="text"
                placeholder="TRXX XXXX XXXX XXXX XXXX XXXX XX"
                value={toIBAN}
                onChange={(e) => setToIBAN(e.target.value.toUpperCase())}
                required
              />
            </div>

            <div className="form-group">
              <label>{t('amount')} (TL)</label>
              <input
                type="number"
                step="0.01"
                min="0.01"
                placeholder="0.00"
                value={amount}
                onChange={(e) => setAmount(e.target.value)}
                required
              />
            </div>

            <div className="form-group">
              <label>{t('description')}</label>
              <input
                type="text"
                placeholder={t('whatsTransferFor')}
                value={description}
                onChange={(e) => setDescription(e.target.value)}
              />
            </div>

            <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
              {loading ? t('sendingMoney') : t('sendMoney')}
            </button>
          </form>
        </div>

        <div className="section-card">
          <h3>{t('recentTransfers')}</h3>
          {recentTransfers.length === 0 ? (
            <p className="empty-text">{t('noTransfers')}</p>
          ) : (
            <div className="transaction-list">
              {recentTransfers.map((tx) => (
                <div key={tx.id} className="transaction-item">
                  {tx.type === 'TransferIn' ?
                    <FiArrowDownLeft className="tx-icon tx-in" /> :
                    <FiArrowUpRight className="tx-icon tx-out" />
                  }
                  <div className="tx-details">
                    <span className="tx-desc">{tx.description}</span>
                    <span className="tx-date">{formatDate(tx.createdAt)}</span>
                    {tx.relatedIBAN && <span className="tx-iban">{tx.relatedIBAN}</span>}
                  </div>
                  <span className={`tx-amount ${tx.type === 'TransferIn' ? 'amount-in' : 'amount-out'}`}>
                    {tx.type === 'TransferIn' ? '+' : '-'}{formatMoney(tx.amount)}
                  </span>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
