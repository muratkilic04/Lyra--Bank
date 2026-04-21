import Navbar from './Navbar';
import { useLanguage } from '../context/LanguageContext';

export default function Layout({ children }) {
  const { t } = useLanguage();

  return (
    <div className="app-layout">
      <Navbar />
      <main className="main-content">
        {children}
      </main>
      <footer className="footer">
        <p>{t('footerText')}</p>
      </footer>
    </div>
  );
}
