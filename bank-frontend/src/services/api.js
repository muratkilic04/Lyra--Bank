import axios from 'axios';

// Use Vite env variable. Fallback to localhost for local development only.
const API_BASE_URL =
  (import.meta.env.VITE_API_URL ?? 'http://localhost:5000/api').replace(/\/$/, '');

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' }
});

// Automatically attach JWT token to every request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Handle 401 responses (expired token)
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// ===== Auth API =====
export const authAPI = {
  sendCode: (phone, purpose = 'Registration', email = null) =>
    api.post('/auth/send-code', { phone, purpose, email }),
  verifyPhone: (phone, code) =>
    api.post('/auth/verify-phone', { phone, code }),
  register: (data) =>
    api.post('/auth/register', data),
  login: (tcKimlikNo, password) =>
    api.post('/auth/login', { tcKimlikNo, password }),
  forgotPassword: (tcKimlikNo, phone) =>
    api.post('/auth/forgot-password', { tcKimlikNo, phone }),
  resetPassword: (phone, code, newPassword) =>
    api.post('/auth/reset-password', { phone, code, newPassword }),
};

// ===== User API =====
export const userAPI = {
  getProfile: () => api.get('/user/profile'),
  updateProfile: (data) => api.put('/user/profile', data),
};

// ===== Dashboard API =====
export const dashboardAPI = {
  getSummary: () => api.get('/dashboard'),
};

// ===== Account API =====
export const accountAPI = {
  getAll: () => api.get('/account'),
  getById: (id) => api.get(`/account/${id}`),
  create: (currency = 'TRY') => api.post('/account', { currency }),
  deposit: (accountId, amount, description = '') =>
    api.post('/account/deposit', { accountId, amount, description }),
  withdraw: (accountId, amount, description = '') =>
    api.post('/account/withdraw', { accountId, amount, description }),
};

// ===== Transfer API =====
export const transferAPI = {
  transfer: (fromAccountId, toIBAN, amount, description = '') =>
    api.post('/transfer', { fromAccountId, toIBAN, amount, description }),
  getHistory: (accountId) => api.get(`/transfer/history/${accountId}`),
  getAll: (count = 20) => api.get(`/transfer/all?count=${count}`),
};

// ===== Loan API =====
export const loanAPI = {
  getOptions: () => api.get('/loan/options'),
  apply: (data) => api.post('/loan/apply', data),
  getAll: () => api.get('/loan'),
  makePayment: (loanId, accountId) =>
    api.post('/loan/pay', { loanId, accountId }),
  getPayments: (loanId) => api.get(`/loan/${loanId}/payments`),
};

// ===== Card API =====
export const cardAPI = {
  getAll: () => api.get('/card'),
};

// ===== Exchange Rate API =====
export const exchangeRateAPI = {
  getRates: () => api.get('/exchangerate'),
};

// ===== Admin API =====
export const adminAPI = {
  getUsers: () => api.get('/admin/users'),
  getAccounts: () => api.get('/admin/accounts'),
  getLoans: () => api.get('/admin/loans'),
  processLoan: (loanId, approve) =>
    api.put(`/admin/loans/${loanId}`, { approve }),
};

export default api;
