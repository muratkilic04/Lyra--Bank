import { useState, useEffect } from 'react';
import { userAPI } from '../services/api';
import { useLanguage } from '../context/LanguageContext';
import { toast } from 'react-toastify';
import { FiUser, FiEdit3, FiSave } from 'react-icons/fi';

export default function Profile() {
  const [profile, setProfile] = useState(null);
  const [editing, setEditing] = useState(false);
  const [formData, setFormData] = useState({ firstName: '', lastName: '', email: '' });
  const [loading, setLoading] = useState(true);
  const { t } = useLanguage();

  useEffect(() => {
    fetchProfile();
  }, []);

  const fetchProfile = async () => {
    try {
      const res = await userAPI.getProfile();
      if (res.data.success) {
        setProfile(res.data.data);
        setFormData({
          firstName: res.data.data.firstName,
          lastName: res.data.data.lastName,
          email: res.data.data.email
        });
      }
    } catch (err) {
      toast.error(t('error'));
    } finally {
      setLoading(false);
    }
  };

  const handleSave = async (e) => {
    e.preventDefault();
    try {
      const res = await userAPI.updateProfile(formData);
      if (res.data.success) {
        setProfile(res.data.data);
        setEditing(false);
        toast.success(t('success'));
      } else {
        toast.error(res.data.message);
      }
    } catch (err) {
      toast.error(err.response?.data?.message || t('error'));
    }
  };

  if (loading) return <div className="loading">{t('loading')}</div>;
  if (!profile) return <div className="error">{t('error')}</div>;

  return (
    <div className="profile-page">
      <h1>{t('myProfile')}</h1>

      <div className="profile-card">
        <div className="profile-avatar">
          <FiUser />
        </div>
        <h2>{profile.firstName} {profile.lastName}</h2>
        <span className={`role-badge ${profile.role.toLowerCase()}`}>{profile.role}</span>

        <div className="profile-details">
          {!editing ? (
            <>
              <div className="detail-row">
                <span className="detail-label">{t('tcKimlikNo')}</span>
                <span className="detail-value">{profile.tcKimlikNo}</span>
              </div>
              <div className="detail-row">
                <span className="detail-label">{t('firstName')}</span>
                <span className="detail-value">{profile.firstName}</span>
              </div>
              <div className="detail-row">
                <span className="detail-label">{t('lastName')}</span>
                <span className="detail-value">{profile.lastName}</span>
              </div>
              <div className="detail-row">
                <span className="detail-label">{t('email')}</span>
                <span className="detail-value">{profile.email || '-'}</span>
              </div>
              <div className="detail-row">
                <span className="detail-label">{t('phone')}</span>
                <span className="detail-value">{profile.phone}</span>
              </div>
              <div className="detail-row">
                <span className="detail-label">{t('memberSince')}</span>
                <span className="detail-value">
                  {new Date(profile.createdAt).toLocaleDateString('tr-TR')}
                </span>
              </div>
              <button className="btn btn-primary" onClick={() => setEditing(true)}>
                <FiEdit3 /> {t('editProfile')}
              </button>
            </>
          ) : (
            <form onSubmit={handleSave}>
              <div className="form-group">
                <label>{t('firstName')}</label>
                <input type="text" value={formData.firstName}
                  onChange={(e) => setFormData({ ...formData, firstName: e.target.value })} required />
              </div>
              <div className="form-group">
                <label>{t('lastName')}</label>
                <input type="text" value={formData.lastName}
                  onChange={(e) => setFormData({ ...formData, lastName: e.target.value })} required />
              </div>
              <div className="form-group">
                <label>{t('email')}</label>
                <input type="email" value={formData.email}
                  onChange={(e) => setFormData({ ...formData, email: e.target.value })} />
              </div>
              <div className="profile-actions">
                <button type="submit" className="btn btn-primary"><FiSave /> {t('save')}</button>
                <button type="button" className="btn btn-outline" onClick={() => setEditing(false)}>{t('cancel')}</button>
              </div>
            </form>
          )}
        </div>
      </div>
    </div>
  );
}
