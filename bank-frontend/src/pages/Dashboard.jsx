import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { dashboardAPI } from '../services/api';
import { useAuth } from '../context/AuthContext';
import { useLanguage } from '../context/LanguageContext';
import { toast } from 'react-toastify';
import { FiDollarSign, FiSend, FiCreditCard, FiTrendingUp, FiArrowUpRight, FiArrowDownLeft } from 'react-icons/fi';

export default function Dashboard() {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const { user } = useAuth();
  const { t } = useLanguage();

  useEffect(() => {
    fetchDashboard();
  }, []);

  const fetchDashboard = async () => {
    try {
      const res = await dashboardAPI.getSummary();
      if (res.data.success) setData(res.data.data);
    } catch (err) {
      toast.error(t('error'));
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div className="loading">{t('loading')}</div>;
  if (!data) return <div className="error">{t('error')}</div>;

  const formatMoney = (amount) => {
    return new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(amount);
  };

  const formatDate = (dateStr) => {
    return new Date(dateStr).toLocaleDateString('tr-TR', {
      day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit'
    });
  };

  const getTransactionIcon = (type) => {
    if (type === 'Deposit' || type === 'TransferIn' || type === 'LoanDisbursement')
      return <FiArrowDownLeft className="tx-icon tx-in" />;
    return <FiArrowUpRight className="tx-icon tx-out" />;
  };

  const getTransactionColor = (type) => {
    if (type === 'Deposit' || type === 'TransferIn' || type === 'LoanDisbursement') return 'amount-in';
    return 'amount-out';
  };

  return (
    <div className="dashboard-page">
      <div className="dashboard-header">
        <div>
          <h1>{t('welcome')}, {user?.fullName}!</h1>
          <p>{t('financialOverview')}</p>
        </div>
      </div>

      <div className="summary-cards">
        <div className="summary-card balance-card">
          <div className="card-icon"><FiDollarSign /></div>
          <div className="card-info">
            <span className="card-label">{t('totalBalance')}</span>
            <span className="card-amount">{formatMoney(data.totalBalance)}</span>
          </div>
        </div>
        <div className="summary-card">
          <div className="card-icon"><FiCreditCard /></div>
          <div className="card-info">
            <span className="card-label">{t('accounts')}</span>
            <span className="card-amount">{data.accounts.length}</span>
          </div>
        </div>
        <div className="summary-card">
          <div className="card-icon"><FiTrendingUp /></div>
          <div className="card-info">
            <span className="card-label">{t('activeLoans')}</span>
            <span className="card-amount">{data.activeLoans.length}</span>
          </div>
        </div>
        <div className="summary-card">
          <div className="card-icon"><FiCreditCard /></div>
          <div className="card-info">
            <span className="card-label">{t('cards')}</span>
            <span className="card-amount">{data.cards.length}</span>
          </div>
        </div>
      </div>

      <div className="quick-actions">
        <h3>{t('quickActions')}</h3>
        <div className="action-buttons">
          <Link to="/transfer" className="action-btn"><FiSend /> {t('transferMoney')}</Link>
          <Link to="/accounts" className="action-btn"><FiCreditCard /> {t('viewAccounts')}</Link>
          <Link to="/loans" className="action-btn"><FiDollarSign /> {t('applyForLoan')}</Link>
          <Link to="/cards" className="action-btn"><FiCreditCard /> {t('myCards')}</Link>
        </div>
      </div>

      <div className="dashboard-grid">
        <div className="dashboard-section">
          <div className="section-header">
            <h3>{t('recentTransactions')}</h3>
            <Link to="/accounts" className="see-all">{t('seeAll')}</Link>
          </div>
          {data.recentTransactions.length === 0 ? (
            <p className="empty-text">{t('noTransactions')}</p>
          ) : (
            <div className="transaction-list">
              {data.recentTransactions.map((tx) => (
                <div key={tx.id} className="transaction-item">
                  {getTransactionIcon(tx.type)}
                  <div className="tx-details">
                    <span className="tx-desc">{tx.description}</span>
                    <span className="tx-date">{formatDate(tx.createdAt)}</span>
                  </div>
                  <span className={`tx-amount ${getTransactionColor(tx.type)}`}>
                    {tx.type === 'Deposit' || tx.type === 'TransferIn' || tx.type === 'LoanDisbursement' ? '+' : '-'}
                    {formatMoney(tx.amount)}
                  </span>
                </div>
              ))}
            </div>
          )}
        </div>

        <div className="dashboard-section">
          <h3>{t('exchangeRates')}</h3>
          <div className="rates-list">
            {data.exchangeRates.map((rate, idx) => (
              <div key={idx} className="rate-item">
                <div className="rate-pair">
                  <span className="rate-from">{rate.fromCurrency}</span>
                  <span className="rate-arrow">/</span>
                  <span className="rate-to">{rate.toCurrency}</span>
                </div>
                <span className="rate-value">{rate.rate.toFixed(4)}</span>
              </div>
            ))}
          </div>
        </div>

        <div className="dashboard-section">
          <div className="section-header">
            <h3>{t('myAccounts')}</h3>
            <Link to="/accounts" className="see-all">{t('manage')}</Link>
          </div>
          {data.accounts.map((acc) => (
            <div key={acc.id} className="account-mini-card">
              <div className="acc-info">
                <span className="acc-currency">{acc.currency}</span>
                <span className="acc-iban">{acc.iban}</span>
              </div>
              <span className="acc-balance">{formatMoney(acc.balance)}</span>
            </div>
          ))}
        </div>

        <div className="dashboard-section">
          <div className="section-header">
            <h3>{t('loanSummary')}</h3>
            <Link to="/loans" className="see-all">{t('viewAll')}</Link>
          </div>
          {data.activeLoans.length === 0 ? (
            <p className="empty-text">{t('noActiveLoans')}</p>
          ) : (
            data.activeLoans.map((loan) => (
              <div key={loan.id} className="loan-mini-card">
                <div className="loan-info">
                  <span className="loan-type">{loan.loanType}</span>
                  <span className={`loan-status status-${loan.status.toLowerCase()}`}>{loan.status}</span>
                </div>
                <div className="loan-details">
                  <span>{t('remaining')}: {formatMoney(loan.remainingAmount)}</span>
                  <span>{t('monthly')}: {formatMoney(loan.monthlyPayment)}</span>
                </div>
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
}
