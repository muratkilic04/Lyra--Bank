import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useLanguage } from '../context/LanguageContext';
import { authAPI } from '../services/api';
import { toast } from 'react-toastify';
import { FiLock } from 'react-icons/fi';

export default function ForgotPassword() {
  const [step, setStep] = useState(1);
  const [tcKimlikNo, setTcKimlikNo] = useState('');
  const [phone, setPhone] = useState('');
  const [code, setCode] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [demoCode, setDemoCode] = useState('');
  const [loading, setLoading] = useState(false);
  const { t } = useLanguage();
  const navigate = useNavigate();

  const handleSendCode = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await authAPI.forgotPassword(tcKimlikNo, phone);
      if (res.data.success) {
        const match = res.data.message.match(/Demo code: (\d+)/);
        if (match) setDemoCode(match[1]);
        toast.success(t('success'));
        setStep(2);
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    } finally {
      setLoading(false);
    }
  };

  const handleResetPassword = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await authAPI.resetPassword(phone, code, newPassword);
      if (res.data.success) {
        toast.success(t('success'));
        navigate('/login');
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
          <FiLock className="auth-icon" />
          <h2>{t('resetPassword')}</h2>
        </div>

        {step === 1 && (
          <form onSubmit={handleSendCode} className="auth-form">
            <div className="form-group">
              <label>{t('tcKimlikNo')}</label>
              <input type="text" value={tcKimlikNo} onChange={(e) => setTcKimlikNo(e.target.value)}
                placeholder={t('enterTC')} maxLength={11} required />
            </div>
            <div className="form-group">
              <label>{t('phoneNumber')}</label>
              <input type="tel" value={phone} onChange={(e) => setPhone(e.target.value)}
                placeholder="05XX XXX XXXX" required />
            </div>
            <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
              {loading ? t('sending') : t('sendResetCode')}
            </button>
          </form>
        )}

        {step === 2 && (
          <form onSubmit={handleResetPassword} className="auth-form">
            <div className="form-group">
              <label>{t('verificationCode')}</label>
              <input type="text" value={code} onChange={(e) => setCode(e.target.value)}
                placeholder={t('enterCode')} maxLength={6} required />
              {demoCode && <small className="demo-code">Demo code: <strong>{demoCode}</strong></small>}
            </div>
            <div className="form-group">
              <label>{t('newPassword')}</label>
              <input type="password" value={newPassword} onChange={(e) => setNewPassword(e.target.value)}
                placeholder={t('enterPassword')} required />
            </div>
            <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
              {loading ? t('resetting') : t('resetPassword')}
            </button>
          </form>
        )}

        <div className="auth-footer">
          <Link to="/login">{t('backToLogin')}</Link>
        </div>
      </div>
    </div>
  );
}
