import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import { AuthProvider } from './context/AuthContext';
import { LanguageProvider } from './context/LanguageContext';
import { ThemeProvider } from './context/ThemeContext';
import Layout from './components/Layout';
import ProtectedRoute from './components/ProtectedRoute';

// Pages
import Home from './pages/Home';
import Login from './pages/Login';
import Register from './pages/Register';
import ForgotPassword from './pages/ForgotPassword';
import Dashboard from './pages/Dashboard';
import Accounts from './pages/Accounts';
import Transfer from './pages/Transfer';
import Loans from './pages/Loans';
import Cards from './pages/Cards';
import Profile from './pages/Profile';
import Admin from './pages/Admin';

import './App.css';

function App() {
  return (
    <ThemeProvider>
    <LanguageProvider>
    <AuthProvider>
      <Router>
        <Layout>
          <Routes>
            {/* Public Routes */}
            <Route path="/" element={<Home />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            <Route path="/forgot-password" element={<ForgotPassword />} />

            {/* Protected Routes (logged-in users) */}
            <Route path="/dashboard" element={
              <ProtectedRoute><Dashboard /></ProtectedRoute>
            } />
            <Route path="/accounts" element={
              <ProtectedRoute><Accounts /></ProtectedRoute>
            } />
            <Route path="/transfer" element={
              <ProtectedRoute><Transfer /></ProtectedRoute>
            } />
            <Route path="/loans" element={
              <ProtectedRoute><Loans /></ProtectedRoute>
            } />
            <Route path="/cards" element={
              <ProtectedRoute><Cards /></ProtectedRoute>
            } />
            <Route path="/profile" element={
              <ProtectedRoute><Profile /></ProtectedRoute>
            } />

            {/* Admin Only Route */}
            <Route path="/admin" element={
              <ProtectedRoute adminOnly><Admin /></ProtectedRoute>
            } />
          </Routes>
        </Layout>
        <ToastContainer position="top-right" autoClose={3000} theme="colored" />
      </Router>
    </AuthProvider>
    </LanguageProvider>
    </ThemeProvider>
  );
}

export default App;
