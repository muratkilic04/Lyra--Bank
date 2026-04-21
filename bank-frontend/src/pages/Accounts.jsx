import { useState, useEffect } from 'react';
import { accountAPI, transferAPI } from '../services/api';
import { useLanguage } from '../context/LanguageContext';
import { toast } from 'react-toastify';
import { FiPlus, FiArrowUpRight, FiArrowDownLeft, FiCopy, FiCheck } from 'react-icons/fi';

export default function Accounts() {
  const [accounts, setAccounts] = useState([]);
  const [transactions, setTransactions] = useState([]);
  const [selectedAccount, setSelectedAccount] = useState(null);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(null);
  const [amount, setAmount] = useState('');
  const [description, setDescription] = useState('');
  const [newCurrency, setNewCurrency] = useState('TRY');
  const [copiedIban, setCopiedIban] = useState(null);
  const { t } = useLanguage();

  useEffect(() => { fetchAccounts(); }, []);

  const fetchAccounts = async () => {
    try {
      const res = await accountAPI.getAll();
      if (res.data.success) {
        setAccounts(res.data.data);
        if (res.data.data.length > 0 && !selectedAccount) {
          setSelectedAccount(res.data.data[0]);
          fetchTransactions(res.data.data[0].id);
        }
      }
    } catch (err) {
      toast.error(t('error'));
    } finally {
      setLoading(false);
    }
  };

  const fetchTransactions = async (accountId) => {
    try {
      const res = await transferAPI.getHistory(accountId);
      if (res.data.success) setTransactions(res.data.data);
    } catch (err) {
      setTransactions([]);
    }
  };

  const handleSelectAccount = (account) => {
    setSelectedAccount(account);
    fetchTransactions(account.id);
  };

  const handleDeposit = async (e) => {
    e.preventDefault();
    try {
      const res = await accountAPI.deposit(selectedAccount.id, parseFloat(amount), description);
      if (res.data.success) {
        toast.success(t('success'));
        setShowModal(null);
        setAmount('');
        setDescription('');
        fetchAccounts();
        fetchTransactions(selectedAccount.id);
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    }
  };

  const handleWithdraw = async (e) => {
    e.preventDefault();
    try {
      const res = await accountAPI.withdraw(selectedAccount.id, parseFloat(amount), description);
      if (res.data.success) {
        toast.success(t('success'));
        setShowModal(null);
        setAmount('');
        setDescription('');
        fetchAccounts();
        fetchTransactions(selectedAccount.id);
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    }
  };

  const handleCreateAccount = async (e) => {
    e.preventDefault();
    try {
      const res = await accountAPI.create(newCurrency);
      if (res.data.success) {
        toast.success(t('success'));
        setShowModal(null);
        fetchAccounts();
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    }
  };

  const formatMoney = (amount) =>
    new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(amount);

  const formatDate = (dateStr) =>
    new Date(dateStr).toLocaleDateString('tr-TR', {
      day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit'
    });

  if (loading) return <div className="loading">{t('loading')}</div>;

  return (
    <div className="accounts-page">
      <div className="page-header">
        <h1>{t('myAccounts')}</h1>
        <button className="btn btn-primary" onClick={() => setShowModal('create')}>
          <FiPlus /> {t('newAccount')}
        </button>
      </div>

      <div className="account-cards">
        {accounts.map((acc) => (
          <div
            key={acc.id}
            className={`account-card ${selectedAccount?.id === acc.id ? 'selected' : ''}`}
            onClick={() => handleSelectAccount(acc)}
          >
            <div className="acc-header">
              <span className="acc-currency-badge">{acc.currency}</span>
              <span className={`acc-status ${acc.isActive ? 'active' : 'inactive'}`}>
                {acc.isActive ? t('active') : t('inactive')}
              </span>
            </div>
            <div className="acc-balance-large">{formatMoney(acc.balance)}</div>
            <div className="acc-iban-small" style={{ display: 'flex', alignItems: 'center', gap: '6px' }}>
              <span>{acc.iban}</span>
              <button
                className="copy-btn"
                title="IBAN Kopyala"
                onClick={(e) => {
                  e.stopPropagation();
                  navigator.clipboard.writeText(acc.iban);
                  setCopiedIban(acc.id);
                  toast.success('IBAN kopyalandı!');
                  setTimeout(() => setCopiedIban(null), 2000);
                }}
              >
                {copiedIban === acc.id ? <FiCheck style={{ color: '#059669' }} /> : <FiCopy />}
              </button>
            </div>
            <div className="acc-number-small">{t('account')}: {acc.accountNumber}</div>
          </div>
        ))}
      </div>

      {selectedAccount && (
        <div className="account-actions">
          <button className="btn btn-success" onClick={() => setShowModal('deposit')}>
            <FiArrowDownLeft /> {t('deposit')}
          </button>
          <button className="btn btn-warning" onClick={() => setShowModal('withdraw')}>
            <FiArrowUpRight /> {t('withdraw')}
          </button>
        </div>
      )}

      {selectedAccount && (
        <div className="section-card">
          <h3>{t('transactionHistory')} - {selectedAccount.currency}</h3>
          {transactions.length === 0 ? (
            <p className="empty-text">{t('noTransactionsAccount')}</p>
          ) : (
            <div className="transaction-table">
              <table>
                <thead>
                  <tr>
                    <th>{t('date')}</th>
                    <th>{t('type')}</th>
                    <th>{t('description')}</th>
                    <th>{t('amount')}</th>
                  </tr>
                </thead>
                <tbody>
                  {transactions.map((tx) => (
                    <tr key={tx.id}>
                      <td>{formatDate(tx.createdAt)}</td>
                      <td><span className={`tx-type-badge ${tx.type.toLowerCase()}`}>{tx.type}</span></td>
                      <td>{tx.description}</td>
                      <td className={tx.type === 'Deposit' || tx.type === 'TransferIn' || tx.type === 'LoanDisbursement' ? 'amount-in' : 'amount-out'}>
                        {tx.type === 'Deposit' || tx.type === 'TransferIn' || tx.type === 'LoanDisbursement' ? '+' : '-'}
                        {formatMoney(tx.amount)}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      {showModal && (
        <div className="modal-overlay" onClick={() => setShowModal(null)}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            {showModal === 'create' && (
              <>
                <h3>{t('createNewAccount')}</h3>
                <form onSubmit={handleCreateAccount}>
                  <div className="form-group">
                    <label>{t('currency')}</label>
                    <select value={newCurrency} onChange={(e) => setNewCurrency(e.target.value)}>
                      <option value="TRY">TRY - Turkish Lira</option>
                      <option value="USD">USD - US Dollar</option>
                      <option value="EUR">EUR - Euro</option>
                    </select>
                  </div>
                  <button type="submit" className="btn btn-primary btn-block">{t('createAccount')}</button>
                </form>
              </>
            )}
            {(showModal === 'deposit' || showModal === 'withdraw') && (
              <>
                <h3>{showModal === 'deposit' ? t('depositMoney') : t('withdrawMoney')}</h3>
                <form onSubmit={showModal === 'deposit' ? handleDeposit : handleWithdraw}>
                  <div className="form-group">
                    <label>{t('amount')} (TL)</label>
                    <input type="number" step="0.01" min="0.01" value={amount}
                      onChange={(e) => setAmount(e.target.value)} placeholder={t('enterAmount')} required />
                  </div>
                  <div className="form-group">
                    <label>{t('description')}</label>
                    <input type="text" value={description}
                      onChange={(e) => setDescription(e.target.value)} />
                  </div>
                  <button type="submit" className="btn btn-primary btn-block">
                    {showModal === 'deposit' ? t('deposit') : t('withdraw')}
                  </button>
                </form>
              </>
            )}
            <button className="btn btn-outline btn-block mt-2" onClick={() => setShowModal(null)}>{t('cancel')}</button>
          </div>
        </div>
      )}
    </div>
  );
}
