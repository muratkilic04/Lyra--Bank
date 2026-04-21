import { useState, useEffect } from 'react';
import { loanAPI, accountAPI } from '../services/api';
import { useLanguage } from '../context/LanguageContext';
import { toast } from 'react-toastify';
import { FiDollarSign, FiCheck, FiClock, FiX } from 'react-icons/fi';

export default function Loans() {
  const [loanOptions, setLoanOptions] = useState([]);
  const [myLoans, setMyLoans] = useState([]);
  const [accounts, setAccounts] = useState([]);
  const [showApplyModal, setShowApplyModal] = useState(false);
  const [showPayModal, setShowPayModal] = useState(null);
  const [selectedOption, setSelectedOption] = useState(null);
  const [applicationData, setApplicationData] = useState({ amount: '', termMonths: '', accountId: '' });
  const [loading, setLoading] = useState(true);
  const [payments, setPayments] = useState({});
  const { t } = useLanguage();

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [optionsRes, loansRes, accountsRes] = await Promise.all([
        loanAPI.getOptions(),
        loanAPI.getAll(),
        accountAPI.getAll()
      ]);
      if (optionsRes.data.success) setLoanOptions(optionsRes.data.data);
      if (loansRes.data.success) setMyLoans(loansRes.data.data);
      if (accountsRes.data.success) {
        setAccounts(accountsRes.data.data);
        if (accountsRes.data.data.length > 0) {
          setApplicationData(d => ({ ...d, accountId: accountsRes.data.data[0].id.toString() }));
        }
      }
    } catch (err) {
      toast.error(t('error'));
    } finally {
      setLoading(false);
    }
  };

  const handleApply = async (e) => {
    e.preventDefault();
    try {
      const res = await loanAPI.apply({
        loanType: selectedOption.loanType,
        amount: parseFloat(applicationData.amount),
        termMonths: parseInt(applicationData.termMonths),
        accountId: parseInt(applicationData.accountId)
      });
      if (res.data.success) {
        toast.success(t('success'));
        setShowApplyModal(false);
        setApplicationData({ amount: '', termMonths: '', accountId: accounts[0]?.id.toString() || '' });
        fetchData();
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    }
  };

  const handlePayment = async (loanId) => {
    const accountId = showPayModal;
    try {
      const res = await loanAPI.makePayment(loanId, parseInt(accountId));
      if (res.data.success) {
        toast.success(t('success'));
        setShowPayModal(null);
        fetchData();
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    }
  };

  const viewPayments = async (loanId) => {
    try {
      const res = await loanAPI.getPayments(loanId);
      if (res.data.success) {
        setPayments({ ...payments, [loanId]: res.data.data });
      }
    } catch (err) {
      toast.error(t('error'));
    }
  };

  const formatMoney = (amount) =>
    new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(amount);

  const getStatusIcon = (status) => {
    switch (status) {
      case 'Active': return <FiCheck className="status-icon active" />;
      case 'Pending': return <FiClock className="status-icon pending" />;
      case 'Rejected': return <FiX className="status-icon rejected" />;
      case 'Completed': return <FiCheck className="status-icon completed" />;
      default: return null;
    }
  };

  if (loading) return <div className="loading">{t('loading')}</div>;

  return (
    <div className="loans-page">
      <div className="page-header">
        <h1>{t('loans')}</h1>
      </div>

      <div className="section-card">
        <h3>{t('availableLoanOptions')}</h3>
        <div className="loan-options-grid">
          {loanOptions.map((opt, idx) => (
            <div key={idx} className="loan-option-card">
              <h4>{opt.loanType}</h4>
              <div className="loan-rate">{opt.interestRate}% <small>{t('interestRate')}</small></div>
              <div className="loan-details-grid">
                <div><span>{t('minAmount')}</span><strong>{formatMoney(opt.minAmount)}</strong></div>
                <div><span>{t('maxAmount')}</span><strong>{formatMoney(opt.maxAmount)}</strong></div>
                <div><span>{t('minTerm')}</span><strong>{opt.minTermMonths} {t('months')}</strong></div>
                <div><span>{t('maxTerm')}</span><strong>{opt.maxTermMonths} {t('months')}</strong></div>
              </div>
              <button className="btn btn-primary btn-block" onClick={() => {
                setSelectedOption(opt);
                setApplicationData({
                  amount: '',
                  termMonths: opt.minTermMonths.toString(),
                  accountId: accounts[0]?.id.toString() || ''
                });
                setShowApplyModal(true);
              }}>
                {t('applyNow')}
              </button>
            </div>
          ))}
        </div>
      </div>

      <div className="section-card">
        <h3>{t('myLoans')}</h3>
        {myLoans.length === 0 ? (
          <p className="empty-text">{t('noLoans')}</p>
        ) : (
          <div className="my-loans-list">
            {myLoans.map((loan) => (
              <div key={loan.id} className="my-loan-card">
                <div className="loan-card-header">
                  <div className="loan-type-info">
                    {getStatusIcon(loan.status)}
                    <h4>{loan.loanType}</h4>
                  </div>
                  <span className={`loan-status status-${loan.status.toLowerCase()}`}>{loan.status}</span>
                </div>
                <div className="loan-card-body">
                  <div className="loan-stat"><span>{t('loanAmount')}</span><strong>{formatMoney(loan.amount)}</strong></div>
                  <div className="loan-stat"><span>{t('interest')}</span><strong>{loan.interestRate}%</strong></div>
                  <div className="loan-stat"><span>{t('term')}</span><strong>{loan.termMonths} {t('months')}</strong></div>
                  <div className="loan-stat"><span>{t('monthly')}</span><strong>{formatMoney(loan.monthlyPayment)}</strong></div>
                  <div className="loan-stat"><span>{t('total')}</span><strong>{formatMoney(loan.totalPayment)}</strong></div>
                  <div className="loan-stat"><span>{t('remaining')}</span><strong>{formatMoney(loan.remainingAmount)}</strong></div>
                  <div className="loan-stat"><span>{t('paid')}</span><strong>{loan.paidInstallments}/{loan.termMonths}</strong></div>
                </div>
                {loan.status === 'Active' && (
                  <div className="loan-progress">
                    <div className="progress-bar">
                      <div className="progress-fill" style={{ width: `${(loan.paidInstallments / loan.termMonths) * 100}%` }}></div>
                    </div>
                    <span className="progress-text">{Math.round((loan.paidInstallments / loan.termMonths) * 100)}% {t('paid')}</span>
                  </div>
                )}
                <div className="loan-card-actions">
                  {loan.status === 'Active' && (
                    <button className="btn btn-success btn-sm" onClick={() => setShowPayModal(loan.id)}>
                      {t('makePayment')}
                    </button>
                  )}
                  <button className="btn btn-outline btn-sm" onClick={() => viewPayments(loan.id)}>
                    {t('paymentHistory')}
                  </button>
                </div>

                {payments[loan.id] && (
                  <div className="payment-history">
                    <h5>{t('paymentHistory')}</h5>
                    {payments[loan.id].length === 0 ? (
                      <p className="empty-text">{t('noPayments')}</p>
                    ) : (
                      <table>
                        <thead><tr><th>#</th><th>{t('amount')}</th><th>{t('date')}</th></tr></thead>
                        <tbody>
                          {payments[loan.id].map(p => (
                            <tr key={p.id}>
                              <td>{p.installmentNumber}</td>
                              <td>{formatMoney(p.amount)}</td>
                              <td>{new Date(p.paymentDate).toLocaleDateString('tr-TR')}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    )}
                  </div>
                )}
              </div>
            ))}
          </div>
        )}
      </div>

      {showApplyModal && selectedOption && (
        <div className="modal-overlay" onClick={() => setShowApplyModal(false)}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <h3>{selectedOption.loanType}</h3>
            <form onSubmit={handleApply}>
              <div className="form-group">
                <label>{t('amount')} ({formatMoney(selectedOption.minAmount)} - {formatMoney(selectedOption.maxAmount)})</label>
                <input type="number" min={selectedOption.minAmount} max={selectedOption.maxAmount}
                  value={applicationData.amount}
                  onChange={(e) => setApplicationData({ ...applicationData, amount: e.target.value })}
                  placeholder={t('enterAmount')} required />
              </div>
              <div className="form-group">
                <label>{t('term')} ({selectedOption.minTermMonths} - {selectedOption.maxTermMonths} {t('months')})</label>
                <input type="number" min={selectedOption.minTermMonths} max={selectedOption.maxTermMonths}
                  value={applicationData.termMonths}
                  onChange={(e) => setApplicationData({ ...applicationData, termMonths: e.target.value })}
                  required />
              </div>
              <div className="form-group">
                <label>{t('depositAccount')}</label>
                <select value={applicationData.accountId}
                  onChange={(e) => setApplicationData({ ...applicationData, accountId: e.target.value })}>
                  {accounts.map(a => (
                    <option key={a.id} value={a.id}>{a.currency} - {a.iban}</option>
                  ))}
                </select>
              </div>
              <button type="submit" className="btn btn-primary btn-block">{t('submitApplication')}</button>
            </form>
            <button className="btn btn-outline btn-block mt-2" onClick={() => setShowApplyModal(false)}>{t('cancel')}</button>
          </div>
        </div>
      )}

      {showPayModal && (
        <div className="modal-overlay" onClick={() => setShowPayModal(null)}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <h3>{t('makePayment')}</h3>
            <div className="form-group">
              <label>{t('payFromAccount')}</label>
              <select id="payAccount" defaultValue={accounts[0]?.id}>
                {accounts.map(a => (
                  <option key={a.id} value={a.id}>{a.currency} - {a.iban} ({formatMoney(a.balance)})</option>
                ))}
              </select>
            </div>
            <p className="payment-info">
              {t('monthlyPayment')}: {formatMoney(myLoans.find(l => l.id === showPayModal)?.monthlyPayment || 0)}
            </p>
            <button className="btn btn-primary btn-block" onClick={() => {
              handlePayment(showPayModal);
            }}>
              {t('confirmPayment')}
            </button>
            <button className="btn btn-outline btn-block mt-2" onClick={() => setShowPayModal(null)}>{t('cancel')}</button>
          </div>
        </div>
      )}
    </div>
  );
}
