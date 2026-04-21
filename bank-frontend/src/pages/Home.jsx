import { Link } from 'react-router-dom';
import { useLanguage } from '../context/LanguageContext';
import { FiShield, FiSend, FiTrendingUp, FiCreditCard } from 'react-icons/fi';

export default function Home() {
  const { t } = useLanguage();

  return (
    <div className="home-page">
      {/* Hero Section */}
      <section className="hero">
        <div className="hero-content">
          <h1>{t('heroTitle1')}<br /><span className="text-gradient">{t('heroTitle2')}</span></h1>
          <p>{t('heroDesc')}</p>
          <div className="hero-buttons">
            <Link to="/register" className="btn btn-primary btn-lg">{t('getStarted')}</Link>
            <Link to="/login" className="btn btn-outline btn-lg">{t('login')}</Link>
          </div>
        </div>
        <div className="hero-visual">
          <div className="hero-card">
            <div className="card-chip"></div>
            <div className="card-number">**** **** **** 4289</div>
            <div className="card-info">
              <div>
                <span className="card-label">{t('cardHolder')}</span>
                <span className="card-value">AHMET YILMAZ</span>
              </div>
              <div>
                <span className="card-label">{t('expires')}</span>
                <span className="card-value">09/28</span>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="features-section">
        <h2>{t('whyChoose')}</h2>
        <div className="features-grid">
          <div className="feature-card">
            <FiShield className="feature-icon" />
            <h3>{t('secureBanking')}</h3>
            <p>{t('secureDesc')}</p>
          </div>
          <div className="feature-card">
            <FiSend className="feature-icon" />
            <h3>{t('easyTransfers')}</h3>
            <p>{t('easyTransfersDesc')}</p>
          </div>
          <div className="feature-card">
            <FiTrendingUp className="feature-icon" />
            <h3>{t('loanOptions')}</h3>
            <p>{t('loanOptionsDesc')}</p>
          </div>
          <div className="feature-card">
            <FiCreditCard className="feature-icon" />
            <h3>{t('cardManagement')}</h3>
            <p>{t('cardManagementDesc')}</p>
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section className="cta-section">
        <h2>{t('readyToStart')}</h2>
        <p>{t('readyDesc')}</p>
        <Link to="/register" className="btn btn-primary btn-lg">{t('createAccount')}</Link>
      </section>
    </div>
  );
}
