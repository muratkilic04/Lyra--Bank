import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useLanguage } from '../context/LanguageContext';
import { authAPI } from '../services/api';
import { toast } from 'react-toastify';
import { FiUserPlus } from 'react-icons/fi';

export default function Register() {
  const [step, setStep] = useState(1);
  const [phone, setPhone] = useState('');
  const [email, setEmail] = useState('');
  const [code, setCode] = useState('');
  const [formData, setFormData] = useState({
    tcKimlikNo: '',
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    confirmPassword: ''
  });
  const [loading, setLoading] = useState(false);
  const [demoCode, setDemoCode] = useState('');
  const { login } = useAuth();
  const { t } = useLanguage();
  const navigate = useNavigate();

  const handleSendCode = async (e) => {
    e.preventDefault();
    if (!phone || phone.length < 10) {
      toast.error(t('error'));
      return;
    }
    setLoading(true);
    try {
      const res = await authAPI.sendCode(phone, 'Registration', email);
      if (res.data.success) {
        // Backend demo mode returns the code in the message (TR: "Demo kod", EN fallback: "Demo code")
        const match = res.data.message.match(/Demo (?:kod|code):\s*(\d+)/i);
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

  const handleVerifyCode = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await authAPI.verifyPhone(phone, code);
      if (res.data.success) {
        toast.success(t('success'));
        setFormData(prev => ({ ...prev, email: email }));
        setStep(3);
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    } finally {
      setLoading(false);
    }
  };

  const handleRegister = async (e) => {
    e.preventDefault();
    if (formData.password !== formData.confirmPassword) {
      toast.error(t('error'));
      return;
    }
    if (formData.tcKimlikNo.length !== 11) {
      toast.error(t('error'));
      return;
    }
    setLoading(true);
    try {
      const res = await authAPI.register({
        tcKimlikNo: formData.tcKimlikNo,
        firstName: formData.firstName,
        lastName: formData.lastName,
        email: formData.email,
        phone: phone,
        password: formData.password
      });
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
          <FiUserPlus className="auth-icon" />
          <h2>{t('createAccountTitle')}</h2>
          <p>{t('step')} {step} {t('of')} 3</p>
        </div>

        <div className="step-progress">
          <div className={`step-bar ${step >= 1 ? 'active' : ''}`}></div>
          <div className={`step-bar ${step >= 2 ? 'active' : ''}`}></div>
          <div className={`step-bar ${step >= 3 ? 'active' : ''}`}></div>
        </div>

        {step === 1 && (
          <form onSubmit={handleSendCode} className="auth-form">
            <div className="form-group">
              <label>{t('phoneNumber')}</label>
              <input
                type="tel"
                placeholder="05XX XXX XXXX"
                value={phone}
                onChange={(e) => setPhone(e.target.value)}
                required
              />
            </div>
            <div className="form-group">
              <label>{t('email')}</label>
              <input
                type="email"
                placeholder="your@email.com"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required
              />
            </div>
            <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
              {loading ? t('sending') : t('sendCode')}
            </button>
          </form>
        )}

        {step === 2 && (
          <form onSubmit={handleVerifyCode} className="auth-form">
            <div className="form-group">
              <label>{t('verificationCode')}</label>
              <input
                type="text"
                placeholder={t('enterCode')}
                value={code}
                onChange={(e) => setCode(e.target.value)}
                maxLength={6}
                required
              />
              {demoCode && (
                <small className="demo-code">Demo code: <strong>{demoCode}</strong></small>
              )}
            </div>
            <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
              {loading ? t('verifying') : t('verifyCode')}
            </button>
            <button type="button" className="btn btn-outline btn-block" onClick={() => setStep(1)}>
              {t('back')}
            </button>
          </form>
        )}

        {step === 3 && (
          <form onSubmit={handleRegister} className="auth-form">
            <div className="form-group">
              <label>{t('tcKimlikNo')}</label>
              <input
                type="text"
                placeholder={t('enterTC')}
                value={formData.tcKimlikNo}
                onChange={(e) => setFormData({ ...formData, tcKimlikNo: e.target.value })}
                maxLength={11}
                required
              />
            </div>
            <div className="form-row">
              <div className="form-group">
                <label>{t('firstName')}</label>
                <input
                  type="text"
                  value={formData.firstName}
                  onChange={(e) => setFormData({ ...formData, firstName: e.target.value })}
                  required
                />
              </div>
              <div className="form-group">
                <label>{t('lastName')}</label>
                <input
                  type="text"
                  value={formData.lastName}
                  onChange={(e) => setFormData({ ...formData, lastName: e.target.value })}
                  required
                />
              </div>
            </div>
            <div className="form-group">
              <label>{t('email')}</label>
              <input
                type="email"
                placeholder="your@email.com"
                value={formData.email}
                onChange={(e) => setFormData({ ...formData, email: e.target.value })}
              />
            </div>
            <div className="form-group">
              <label>{t('password')}</label>
              <input
                type="password"
                value={formData.password}
                onChange={(e) => setFormData({ ...formData, password: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>{t('confirmPassword')}</label>
              <input
                type="password"
                value={formData.confirmPassword}
                onChange={(e) => setFormData({ ...formData, confirmPassword: e.target.value })}
                required
              />
            </div>
            <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
              {loading ? t('creatingAccount') : t('createAccount')}
            </button>
          </form>
        )}

        <div className="auth-footer">
          <p>{t('alreadyHaveAccount')} <Link to="/login">{t('login')}</Link></p>
        </div>
      </div>
    </div>
  );
}
