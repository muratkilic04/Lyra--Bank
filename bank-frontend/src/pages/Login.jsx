import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useLanguage } from '../context/LanguageContext';
import { authAPI } from '../services/api';
import { toast } from 'react-toastify';
import { FiLogIn } from 'react-icons/fi';

export default function Login() {
  const [tcKimlikNo, setTcKimlikNo] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const { t } = useLanguage();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await authAPI.login(tcKimlikNo, password);
      if (res.data.success) {
        const { token, fullName, role } = res.data.data;
        login(token, { fullName, role });
        toast.success(t('success'));
        navigate('/dashboard');
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div className="auth-header">
          <FiLogIn className="auth-icon" />
          <h2>{t('welcomeBack')}</h2>
          <p>{t('loginToAccount')}</p>
        </div>

        <form onSubmit={handleSubmit} className="auth-form">
          <div className="form-group">
            <label>{t('tcKimlikNo')}</label>
            <input
              type="text"
              placeholder={t('enterTC')}
              value={tcKimlikNo}
              onChange={(e) => setTcKimlikNo(e.target.value)}
              maxLength={11}
              required
            />
          </div>

          <div className="form-group">
            <label>{t('password')}</label>
            <input
              type="password"
              placeholder={t('enterPassword')}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>

          <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
            {loading ? t('loggingIn') : t('login')}
          </button>
        </form>

        <div className="auth-footer">
          <Link to="/forgot-password">{t('forgotPassword')}</Link>
          <p>{t('dontHaveAccount')} <Link to="/register">{t('register')}</Link></p>
        </div>
      </div>
    </div>
  );
}
