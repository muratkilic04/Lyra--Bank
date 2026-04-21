import { useState, useEffect } from 'react';
import { adminAPI } from '../services/api';
import { useLanguage } from '../context/LanguageContext';
import { toast } from 'react-toastify';
import { FiUsers, FiCreditCard, FiDollarSign, FiCheck, FiX } from 'react-icons/fi';

export default function Admin() {
  const [activeTab, setActiveTab] = useState('users');
  const [users, setUsers] = useState([]);
  const [accounts, setAccounts] = useState([]);
  const [loans, setLoans] = useState([]);
  const [loading, setLoading] = useState(true);
  const { t } = useLanguage();

  useEffect(() => {
    fetchAll();
  }, []);

  const fetchAll = async () => {
    try {
      const [usersRes, accountsRes, loansRes] = await Promise.all([
        adminAPI.getUsers(),
        adminAPI.getAccounts(),
        adminAPI.getLoans()
      ]);
      if (usersRes.data.success) setUsers(usersRes.data.data);
      if (accountsRes.data.success) setAccounts(accountsRes.data.data);
      if (loansRes.data.success) setLoans(loansRes.data.data);
    } catch (err) {
      toast.error(t('error'));
    } finally {
      setLoading(false);
    }
  };

  const handleLoanAction = async (loanId, approve) => {
    try {
      const res = await adminAPI.processLoan(loanId, approve);
      if (res.data.success) {
        toast.success(t('success'));
        fetchAll();
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    }
  };

  const formatMoney = (amount) =>
    new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(amount);

  if (loading) return <div className="loading">{t('loading')}</div>;

  return (
    <div className="admin-page">
      <h1>{t('adminPanel')}</h1>

      <div className="admin-tabs">
        <button className={`tab-btn ${activeTab === 'users' ? 'active' : ''}`}
          onClick={() => setActiveTab('users')}>
          <FiUsers /> {t('users')} ({users.length})
        </button>
        <button className={`tab-btn ${activeTab === 'accounts' ? 'active' : ''}`}
          onClick={() => setActiveTab('accounts')}>
          <FiCreditCard /> {t('accounts')} ({accounts.length})
        </button>
        <button className={`tab-btn ${activeTab === 'loans' ? 'active' : ''}`}
          onClick={() => setActiveTab('loans')}>
          <FiDollarSign /> {t('loans')} ({loans.length})
        </button>
      </div>

      {activeTab === 'users' && (
        <div className="section-card">
          <h3>{t('allUsers')}</h3>
          <div className="admin-table-wrapper">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>{t('id')}</th>
                  <th>{t('name')}</th>
                  <th>{t('tcKimlikNo')}</th>
                  <th>{t('email')}</th>
                  <th>{t('phone')}</th>
                  <th>{t('role')}</th>
                  <th>{t('accounts')}</th>
                  <th>{t('created')}</th>
                </tr>
              </thead>
              <tbody>
                {users.map((u) => (
                  <tr key={u.id}>
                    <td>{u.id}</td>
                    <td>{u.fullName}</td>
                    <td>{u.tcKimlikNo}</td>
                    <td>{u.email || '-'}</td>
                    <td>{u.phone}</td>
                    <td><span className={`role-badge ${u.role.toLowerCase()}`}>{u.role}</span></td>
                    <td>{u.accountCount}</td>
                    <td>{new Date(u.createdAt).toLocaleDateString('tr-TR')}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {activeTab === 'accounts' && (
        <div className="section-card">
          <h3>{t('allAccounts')}</h3>
          <div className="admin-table-wrapper">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>{t('id')}</th>
                  <th>{t('owner')}</th>
                  <th>{t('accountNumber')}</th>
                  <th>IBAN</th>
                  <th>{t('balance')}</th>
                  <th>{t('currency')}</th>
                  <th>{t('status')}</th>
                  <th>{t('created')}</th>
                </tr>
              </thead>
              <tbody>
                {accounts.map((a) => (
                  <tr key={a.id}>
                    <td>{a.id}</td>
                    <td>{a.ownerName}</td>
                    <td>{a.accountNumber}</td>
                    <td className="iban-cell">{a.iban}</td>
                    <td className="amount-cell">{formatMoney(a.balance)}</td>
                    <td>{a.currency}</td>
                    <td><span className={`status-dot ${a.isActive ? 'active' : 'inactive'}`}>
                      {a.isActive ? t('active') : t('inactive')}
                    </span></td>
                    <td>{new Date(a.createdAt).toLocaleDateString('tr-TR')}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {activeTab === 'loans' && (
        <div className="section-card">
          <h3>{t('allLoans')}</h3>
          <div className="admin-table-wrapper">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>{t('id')}</th>
                  <th>{t('type')}</th>
                  <th>{t('amount')}</th>
                  <th>{t('rate')}</th>
                  <th>{t('term')}</th>
                  <th>{t('monthly')}</th>
                  <th>{t('status')}</th>
                  <th>{t('actions')}</th>
                </tr>
              </thead>
              <tbody>
                {loans.map((l) => (
                  <tr key={l.id}>
                    <td>{l.id}</td>
                    <td>{l.loanType}</td>
                    <td>{formatMoney(l.amount)}</td>
                    <td>{l.interestRate}%</td>
                    <td>{l.termMonths} {t('months')}</td>
                    <td>{formatMoney(l.monthlyPayment)}</td>
                    <td><span className={`loan-status status-${l.status.toLowerCase()}`}>{l.status}</span></td>
                    <td>
                      {l.status === 'Pending' ? (
                        <div className="action-btns">
                          <button className="btn btn-success btn-xs" onClick={() => handleLoanAction(l.id, true)}>
                            <FiCheck /> {t('approve')}
                          </button>
                          <button className="btn btn-danger btn-xs" onClick={() => handleLoanAction(l.id, false)}>
                            <FiX /> {t('reject')}
                          </button>
                        </div>
                      ) : (
                        <span className="text-muted">-</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
