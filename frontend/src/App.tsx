import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { Navbar } from './components/Navbar';
import { Footer } from './components/Footer';
import { LandingPage } from './pages/LandingPage';

export default function App() {
    return (
        <AuthProvider>
            <BrowserRouter>
                <div className="flex min-h-screen flex-col bg-slate-50/60">
                    <Navbar />
                    <div className="flex-1">
                        <Routes>
                            <Route path="/" element={<LandingPage />} />
                            <Route path="*" element={<Navigate to="/" replace />} />
                        </Routes>
                    </div>
                    <Footer />
                </div>
            </BrowserRouter>
        </AuthProvider>
    );
}