import { Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useLanguage } from '../context/LanguageContext';
import { useTheme } from '../context/ThemeContext';
import { FiHome, FiCreditCard, FiDollarSign, FiSend, FiUser, FiLogOut, FiSettings, FiMenu, FiX, FiSun, FiMoon } from 'react-icons/fi';
import { useState } from 'react';

export default function Navbar() {
  const { user, isAuthenticated, isAdmin, logout } = useAuth();
  const { language, t, switchLanguage } = useLanguage();
  const { isDark, toggleTheme } = useTheme();
  const navigate = useNavigate();
  const location = useLocation();
  const [menuOpen, setMenuOpen] = useState(false);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const isActive = (path) => location.pathname === path ? 'nav-link active' : 'nav-link';

  const ThemeToggle = () => (
    <button className="theme-toggle" onClick={toggleTheme} title={isDark ? 'Light Mode' : 'Dark Mode'}>
      {isDark ? <FiSun /> : <FiMoon />}
    </button>
  );

  const LanguageSwitcher = () => (
    <div className="lang-switcher">
      <button className={`lang-btn ${language === 'en' ? 'active' : ''}`} onClick={() => switchLanguage('en')}>EN</button>
      <button className={`lang-btn ${language === 'tr' ? 'active' : ''}`} onClick={() => switchLanguage('tr')}>TR</button>
    </div>
  );

  if (!isAuthenticated) {
    return (
      <nav className="navbar">
        <div className="nav-container">
          <Link to="/" className="nav-brand">
            <FiDollarSign className="brand-icon" />
            <span>LyraBank</span>
          </Link>
          <div className="nav-auth">
            <ThemeToggle />
            <LanguageSwitcher />
            <Link to="/login" className="btn btn-outline">{t('login')}</Link>
            <Link to="/register" className="btn btn-primary">{t('register')}</Link>
          </div>
        </div>
      </nav>
    );
  }

  return (
    <nav className="navbar">
      <div className="nav-container">
        <Link to="/dashboard" className="nav-brand">
          <FiDollarSign className="brand-icon" />
          <span>LyraBank</span>
        </Link>

        <button className="menu-toggle" onClick={() => setMenuOpen(!menuOpen)}>
          {menuOpen ? <FiX /> : <FiMenu />}
        </button>

        <div className={`nav-links ${menuOpen ? 'open' : ''}`}>
          <Link to="/dashboard" className={isActive('/dashboard')} onClick={() => setMenuOpen(false)}>
            <FiHome /> {t('dashboard')}
          </Link>
          <Link to="/accounts" className={isActive('/accounts')} onClick={() => setMenuOpen(false)}>
            <FiCreditCard /> {t('accounts')}
          </Link>
          <Link to="/transfer" className={isActive('/transfer')} onClick={() => setMenuOpen(false)}>
            <FiSend /> {t('transfer')}
          </Link>
          <Link to="/loans" className={isActive('/loans')} onClick={() => setMenuOpen(false)}>
            <FiDollarSign /> {t('loans')}
          </Link>
          <Link to="/cards" className={isActive('/cards')} onClick={() => setMenuOpen(false)}>
            <FiCreditCard /> {t('cards')}
          </Link>
          <Link to="/profile" className={isActive('/profile')} onClick={() => setMenuOpen(false)}>
            <FiUser /> {t('profile')}
          </Link>
          {isAdmin && (
            <Link to="/admin" className={isActive('/admin')} onClick={() => setMenuOpen(false)}>
              <FiSettings /> {t('admin')}
            </Link>
          )}
        </div>

        <div className="nav-user">
          <ThemeToggle />
          <LanguageSwitcher />
          <span className="user-greeting">{t('hi')}, {user?.fullName?.split(' ')[0]}</span>
          <button className="btn btn-outline btn-sm" onClick={handleLogout}>
            <FiLogOut /> {t('logout')}
          </button>
        </div>
      </div>
    </nav>
  );
}
