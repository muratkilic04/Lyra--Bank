import { createContext, useContext, useState, useEffect } from 'react';

const LanguageContext = createContext(null);

// Translation dictionaries
const translations = {
  en: {
    // Navbar
    dashboard: 'Dashboard',
    accounts: 'Accounts',
    transfer: 'Transfer',
    loans: 'Loans',
    cards: 'Cards',
    profile: 'Profile',
    admin: 'Admin',
    login: 'Login',
    register: 'Register',
    logout: 'Logout',
    hi: 'Hi',

    // Home
    heroTitle1: 'Modern Banking,',
    heroTitle2: 'Simplified.',
    heroDesc: 'Manage your finances with ease. Transfer money, apply for loans, track your spending — all in one place.',
    getStarted: 'Get Started',
    whyChoose: 'Why Choose LyraBank?',
    secureBanking: 'Secure Banking',
    secureDesc: 'Your data is protected with industry-standard encryption and JWT authentication.',
    easyTransfers: 'Easy Transfers',
    easyTransfersDesc: 'Send money instantly via IBAN to any account within the system.',
    loanOptions: 'Loan Options',
    loanOptionsDesc: 'Personal, home, car, and education loans with competitive rates.',
    cardManagement: 'Card Management',
    cardManagementDesc: 'View and manage your debit and credit cards from one dashboard.',
    readyToStart: 'Ready to Start?',
    readyDesc: 'Join LyraBank today and experience modern digital banking.',
    createAccount: 'Create Account',

    // Auth
    welcomeBack: 'Welcome Back',
    loginToAccount: 'Login to your LyraBank account',
    tcKimlikNo: 'TC Kimlik No',
    enterTC: 'Enter your 11-digit TC number',
    password: 'Password',
    enterPassword: 'Enter your password',
    loggingIn: 'Logging in...',
    forgotPassword: 'Forgot password?',
    dontHaveAccount: "Don't have an account?",
    alreadyHaveAccount: 'Already have an account?',
    createAccountTitle: 'Create Account',
    step: 'Step',
    of: 'of',
    phoneNumber: 'Phone Number',
    sendCode: 'Send Verification Code',
    sending: 'Sending...',
    verificationCode: 'Verification Code',
    enterCode: 'Enter 6-digit code',
    verifyCode: 'Verify Code',
    verifying: 'Verifying...',
    back: 'Back',
    firstName: 'First Name',
    lastName: 'Last Name',
    email: 'Email',
    confirmPassword: 'Confirm Password',
    creatingAccount: 'Creating Account...',
    resetPassword: 'Reset Password',
    newPassword: 'New Password',
    sendResetCode: 'Send Reset Code',
    resetting: 'Resetting...',
    backToLogin: 'Back to Login',

    // Dashboard
    welcome: 'Welcome',
    financialOverview: "Here's your financial overview",
    totalBalance: 'Total Balance',
    activeLoans: 'Active Loans',
    quickActions: 'Quick Actions',
    transferMoney: 'Transfer Money',
    viewAccounts: 'View Accounts',
    applyForLoan: 'Apply for Loan',
    myCards: 'My Cards',
    recentTransactions: 'Recent Transactions',
    seeAll: 'See all',
    exchangeRates: 'Exchange Rates',
    myAccounts: 'My Accounts',
    manage: 'Manage',
    loanSummary: 'Loan Summary',
    viewAll: 'View all',
    noTransactions: 'No transactions yet',
    noActiveLoans: 'No active loans',
    remaining: 'Remaining',
    monthly: 'Monthly',

    // Accounts
    newAccount: 'New Account',
    active: 'Active',
    inactive: 'Inactive',
    account: 'Account',
    deposit: 'Deposit',
    withdraw: 'Withdraw',
    transactionHistory: 'Transaction History',
    noTransactionsAccount: 'No transactions for this account',
    date: 'Date',
    type: 'Type',
    description: 'Description',
    amount: 'Amount',
    createNewAccount: 'Create New Account',
    currency: 'Currency',
    depositMoney: 'Deposit Money',
    withdrawMoney: 'Withdraw Money',
    enterAmount: 'Enter amount',
    cancel: 'Cancel',

    // Transfer
    sendMoney: 'Send Money',
    fromAccount: 'From Account',
    recipientIBAN: 'Recipient IBAN',
    whatsTransferFor: "What's this transfer for?",
    sendingMoney: 'Sending...',
    recentTransfers: 'Recent Transfers',
    noTransfers: 'No transfers yet',
    available: 'Available',

    // Loans
    availableLoanOptions: 'Available Loan Options',
    interestRate: 'interest rate',
    minAmount: 'Min Amount',
    maxAmount: 'Max Amount',
    minTerm: 'Min Term',
    maxTerm: 'Max Term',
    months: 'months',
    applyNow: 'Apply Now',
    myLoans: 'My Loans',
    noLoans: "You don't have any loans yet",
    loanAmount: 'Amount',
    interest: 'Interest',
    term: 'Term',
    total: 'Total',
    paid: 'paid',
    makePayment: 'Make Payment',
    paymentHistory: 'Payment History',
    noPayments: 'No payments yet',
    submitApplication: 'Submit Application',
    confirmPayment: 'Confirm Payment',
    depositAccount: 'Deposit Account',
    payFromAccount: 'Pay from Account',
    monthlyPayment: 'Monthly payment',

    // Cards
    noCards: 'No cards found',
    debitCard: 'Debit Card',
    creditCard: 'Credit Card',
    cardHolder: 'CARD HOLDER',
    expires: 'EXPIRES',
    creditLimit: 'Credit Limit',
    currentDebt: 'Current Debt',

    // Profile
    myProfile: 'My Profile',
    editProfile: 'Edit Profile',
    save: 'Save',
    memberSince: 'Member Since',
    phone: 'Phone',

    // Admin
    adminPanel: 'Admin Panel',
    allUsers: 'All Users',
    allAccounts: 'All Accounts',
    allLoans: 'All Loan Applications',
    users: 'Users',
    name: 'Name',
    role: 'Role',
    created: 'Created',
    owner: 'Owner',
    accountNumber: 'Account Number',
    balance: 'Balance',
    status: 'Status',
    actions: 'Actions',
    approve: 'Approve',
    reject: 'Reject',
    rate: 'Rate',
    id: 'ID',

    // Footer
    footerText: '© 2024 LyraBank - Bank Management System. All rights reserved.',

    // Common
    success: 'Success',
    error: 'Error',
    loading: 'Loading...',
  },
  tr: {
    // Navbar
    dashboard: 'Ana Sayfa',
    accounts: 'Hesaplar',
    transfer: 'Transfer',
    loans: 'Krediler',
    cards: 'Kartlar',
    profile: 'Profil',
    admin: 'Yonetim',
    login: 'Giris Yap',
    register: 'Kayit Ol',
    logout: 'Cikis',
    hi: 'Merhaba',

    // Home
    heroTitle1: 'Modern Bankacilik,',
    heroTitle2: 'Kolaylastirildi.',
    heroDesc: 'Finanslarinizi kolayca yonetin. Para transferi yapin, kredi basvurusu yapin, harcamalarinizi takip edin — hepsi tek bir yerde.',
    getStarted: 'Basla',
    whyChoose: 'Neden LyraBank?',
    secureBanking: 'Guvenli Bankacilik',
    secureDesc: 'Verileriniz endustri standardi sifreleme ve JWT kimlik dogrulama ile korunmaktadir.',
    easyTransfers: 'Kolay Transfer',
    easyTransfersDesc: 'IBAN ile sistem icindeki herhangi bir hesaba aninda para gonderin.',
    loanOptions: 'Kredi Secenekleri',
    loanOptionsDesc: 'Rekabetci oranlarla bireysel, konut, arac ve egitim kredileri.',
    cardManagement: 'Kart Yonetimi',
    cardManagementDesc: 'Banka ve kredi kartlarinizi tek bir panelden goruntuleyip yonetin.',
    readyToStart: 'Baslamaya Hazir misiniz?',
    readyDesc: "LyraBank'a bugün katılın ve modern dijital bankacılık deneyimini yaşayın.",
    createAccount: 'Hesap Olustur',

    // Auth
    welcomeBack: 'Tekrar Hosgeldiniz',
    loginToAccount: 'LyraBank hesabiniza giris yapin',
    tcKimlikNo: 'TC Kimlik No',
    enterTC: '11 haneli TC numaranizi girin',
    password: 'Sifre',
    enterPassword: 'Sifrenizi girin',
    loggingIn: 'Giris yapiliyor...',
    forgotPassword: 'Sifremi unuttum?',
    dontHaveAccount: 'Hesabiniz yok mu?',
    alreadyHaveAccount: 'Zaten hesabiniz var mi?',
    createAccountTitle: 'Hesap Olustur',
    step: 'Adim',
    of: '/',
    phoneNumber: 'Telefon Numarasi',
    sendCode: 'Dogrulama Kodu Gonder',
    sending: 'Gonderiliyor...',
    verificationCode: 'Dogrulama Kodu',
    enterCode: '6 haneli kodu girin',
    verifyCode: 'Kodu Dogrula',
    verifying: 'Dogrulaniyor...',
    back: 'Geri',
    firstName: 'Ad',
    lastName: 'Soyad',
    email: 'E-posta',
    confirmPassword: 'Sifre Tekrar',
    creatingAccount: 'Hesap olusturuluyor...',
    resetPassword: 'Sifre Sifirla',
    newPassword: 'Yeni Sifre',
    sendResetCode: 'Sifirlama Kodu Gonder',
    resetting: 'Sifirlaniyor...',
    backToLogin: 'Girise Don',

    // Dashboard
    welcome: 'Hosgeldiniz',
    financialOverview: 'Finansal ozetiniz',
    totalBalance: 'Toplam Bakiye',
    activeLoans: 'Aktif Krediler',
    quickActions: 'Hizli Islemler',
    transferMoney: 'Para Transfer',
    viewAccounts: 'Hesaplari Gor',
    applyForLoan: 'Kredi Basvurusu',
    myCards: 'Kartlarim',
    recentTransactions: 'Son Islemler',
    seeAll: 'Tumunu gor',
    exchangeRates: 'Doviz Kurlari',
    myAccounts: 'Hesaplarim',
    manage: 'Yonet',
    loanSummary: 'Kredi Ozeti',
    viewAll: 'Tumunu gor',
    noTransactions: 'Henuz islem yok',
    noActiveLoans: 'Aktif kredi yok',
    remaining: 'Kalan',
    monthly: 'Aylik',

    // Accounts
    newAccount: 'Yeni Hesap',
    active: 'Aktif',
    inactive: 'Pasif',
    account: 'Hesap',
    deposit: 'Para Yatir',
    withdraw: 'Para Cek',
    transactionHistory: 'Islem Gecmisi',
    noTransactionsAccount: 'Bu hesap icin islem yok',
    date: 'Tarih',
    type: 'Tur',
    description: 'Aciklama',
    amount: 'Tutar',
    createNewAccount: 'Yeni Hesap Olustur',
    currency: 'Para Birimi',
    depositMoney: 'Para Yatir',
    withdrawMoney: 'Para Cek',
    enterAmount: 'Tutar girin',
    cancel: 'Iptal',

    // Transfer
    sendMoney: 'Para Gonder',
    fromAccount: 'Gonderen Hesap',
    recipientIBAN: 'Alici IBAN',
    whatsTransferFor: 'Transfer aciklamasi',
    sendingMoney: 'Gonderiliyor...',
    recentTransfers: 'Son Transferler',
    noTransfers: 'Henuz transfer yok',
    available: 'Kullanilabilir',

    // Loans
    availableLoanOptions: 'Mevcut Kredi Secenekleri',
    interestRate: 'faiz orani',
    minAmount: 'Min Tutar',
    maxAmount: 'Max Tutar',
    minTerm: 'Min Vade',
    maxTerm: 'Max Vade',
    months: 'ay',
    applyNow: 'Basvur',
    myLoans: 'Kredilerim',
    noLoans: 'Henuz krediniz yok',
    loanAmount: 'Tutar',
    interest: 'Faiz',
    term: 'Vade',
    total: 'Toplam',
    paid: 'odendi',
    makePayment: 'Odeme Yap',
    paymentHistory: 'Odeme Gecmisi',
    noPayments: 'Henuz odeme yok',
    submitApplication: 'Basvuruyu Gonder',
    confirmPayment: 'Odemeyi Onayla',
    depositAccount: 'Yatirilacak Hesap',
    payFromAccount: 'Odeme Hesabi',
    monthlyPayment: 'Aylik taksit',

    // Cards
    noCards: 'Kart bulunamadi',
    debitCard: 'Banka Karti',
    creditCard: 'Kredi Karti',
    cardHolder: 'KART SAHIBI',
    expires: 'SON KULLANMA',
    creditLimit: 'Kredi Limiti',
    currentDebt: 'Mevcut Borc',

    // Profile
    myProfile: 'Profilim',
    editProfile: 'Profili Duzenle',
    save: 'Kaydet',
    memberSince: 'Uyelik Tarihi',
    phone: 'Telefon',

    // Admin
    adminPanel: 'Yonetim Paneli',
    allUsers: 'Tum Kullanicilar',
    allAccounts: 'Tum Hesaplar',
    allLoans: 'Tum Kredi Basvurulari',
    users: 'Kullanicilar',
    name: 'Ad Soyad',
    role: 'Rol',
    created: 'Olusturulma',
    owner: 'Hesap Sahibi',
    accountNumber: 'Hesap No',
    balance: 'Bakiye',
    status: 'Durum',
    actions: 'Islemler',
    approve: 'Onayla',
    reject: 'Reddet',
    rate: 'Oran',
    id: 'ID',

    // Footer
    footerText: '© 2024 LyraBank - Banka Yonetim Sistemi. Tum haklari saklidir.',

    // Common
    success: 'Basarili',
    error: 'Hata',
    loading: 'Yukleniyor...',
  }
};

export function LanguageProvider({ children }) {
  const [language, setLanguage] = useState(() => {
    return localStorage.getItem('language') || 'en';
  });

  useEffect(() => {
    localStorage.setItem('language', language);
  }, [language]);

  const t = (key) => {
    return translations[language]?.[key] || translations.en[key] || key;
  };

  const switchLanguage = (lang) => {
    setLanguage(lang);
  };

  return (
    <LanguageContext.Provider value={{ language, t, switchLanguage }}>
      {children}
    </LanguageContext.Provider>
  );
}

export function useLanguage() {
  const context = useContext(LanguageContext);
  if (!context) throw new Error('useLanguage must be used within LanguageProvider');
  return context;
}
