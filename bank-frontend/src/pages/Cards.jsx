import { useState, useEffect } from 'react';
import { cardAPI } from '../services/api';
import { useLanguage } from '../context/LanguageContext';
import { toast } from 'react-toastify';
import { FiCreditCard } from 'react-icons/fi';

export default function Cards() {
  const [cards, setCards] = useState([]);
  const [loading, setLoading] = useState(true);
  const { t } = useLanguage();

  useEffect(() => {
    fetchCards();
  }, []);

  const fetchCards = async () => {
    try {
      const res = await cardAPI.getAll();
      if (res.data.success) setCards(res.data.data);
    } catch (err) {
      toast.error(t('error'));
    } finally {
      setLoading(false);
    }
  };

  const formatMoney = (amount) =>
    new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(amount);

  if (loading) return <div className="loading">{t('loading')}</div>;

  return (
    <div className="cards-page">
      <h1>{t('myCards')}</h1>

      {cards.length === 0 ? (
        <div className="empty-state">
          <FiCreditCard className="empty-icon" />
          <p>{t('noCards')}</p>
        </div>
      ) : (
        <div className="cards-grid">
          {cards.map((card) => (
            <div key={card.id} className={`bank-card ${card.cardType.toLowerCase()}`}>
              <div className="bank-card-header">
                <span className="card-type-label">{card.cardType === 'Debit' ? t('debitCard') : t('creditCard')}</span>
                <span className={`card-status-dot ${card.isActive ? 'active' : 'inactive'}`}></span>
              </div>
              <div className="card-chip-visual"></div>
              <div className="card-number-display">{card.cardNumber}</div>
              <div className="card-bottom-info">
                <div>
                  <span className="card-label">{t('cardHolder')}</span>
                  <span className="card-value">{card.cardHolderName}</span>
                </div>
                <div>
                  <span className="card-label">{t('expires')}</span>
                  <span className="card-value">{card.expiryDate}</span>
                </div>
              </div>

              {card.cardType === 'Credit' && (
                <div className="credit-info">
                  <div className="credit-stat">
                    <span>{t('creditLimit')}</span>
                    <strong>{formatMoney(card.creditLimit || 0)}</strong>
                  </div>
                  <div className="credit-stat">
                    <span>{t('currentDebt')}</span>
                    <strong className="debt-amount">{formatMoney(card.currentDebt || 0)}</strong>
                  </div>
                  <div className="credit-stat">
                    <span>{t('available')}</span>
                    <strong>{formatMoney((card.creditLimit || 0) - (card.currentDebt || 0))}</strong>
                  </div>
                  <div className="debt-progress">
                    <div className="progress-bar">
                      <div className="progress-fill debt" style={{
                        width: `${card.creditLimit ? ((card.currentDebt || 0) / card.creditLimit) * 100 : 0}%`
                      }}></div>
                    </div>
                  </div>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
