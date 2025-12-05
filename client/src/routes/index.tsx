import { createBrowserRouter, Navigate } from 'react-router-dom';
import { lazy, Suspense } from 'react';
import LoadingSpinner from '../components/common/LoadingSpinner';
import ProtectedRoute from '../components/ProtectedRoute';
import MainLayout from '../components/Layout/MainLayout';

// Eager load critical pages
import Login from '../pages/Login';
import Dashboard from '../pages/Dashboard';

// Lazy load other pages for better initial load performance
const Tenants = lazy(() => import('../pages/Tenants'));
const Trainers = lazy(() => import('../pages/Trainers'));
const Customers = lazy(() => import('../pages/Customers'));
const Rooms = lazy(() => import('../pages/Rooms'));
const Shifts = lazy(() => import('../pages/Shifts'));
const MyShifts = lazy(() => import('../pages/MyShifts'));
const Holidays = lazy(() => import('../pages/Holidays'));
const Packages = lazy(() => import('../pages/Packages'));
const Calendar = lazy(() => import('../pages/Calendar'));
const MyAppointments = lazy(() => import('../pages/MyAppointments'));
const Reports = lazy(() => import('../pages/Reports'));
const PrimReports = lazy(() => import('../pages/PrimReports'));
const CustomerAnalytics = lazy(() => import('../pages/CustomerAnalytics'));
const CompensationReports = lazy(() => import('../pages/CompensationReports'));
const EmailSettings = lazy(() => import('../pages/EmailSettings'));
const EmailTemplate = lazy(() => import('../pages/EmailTemplate'));
const EmailHistory = lazy(() => import('../pages/EmailHistory'));

// Wrapper component for lazy loaded routes
const LazyRoute = ({ children }: { children: React.ReactNode }) => (
  <Suspense fallback={<LoadingSpinner />}>
    {children}
  </Suspense>
);

export const router = createBrowserRouter([
  {
    path: '/login',
    element: <Login />,
  },
  {
    path: '/',
    element: (
      <ProtectedRoute>
        <MainLayout />
      </ProtectedRoute>
    ),
    children: [
      {
        index: true,
        element: <Navigate to="/dashboard" replace />,
      },
      {
        path: 'dashboard',
        element: <Dashboard />,
      },
      {
        path: 'tenants',
        element: <LazyRoute><Tenants /></LazyRoute>,
      },
      {
        path: 'trainers',
        element: <LazyRoute><Trainers /></LazyRoute>,
      },
      {
        path: 'customers',
        element: <LazyRoute><Customers /></LazyRoute>,
      },
      {
        path: 'rooms',
        element: <LazyRoute><Rooms /></LazyRoute>,
      },
      {
        path: 'shifts',
        element: <LazyRoute><Shifts /></LazyRoute>,
      },
      {
        path: 'my-shifts',
        element: <LazyRoute><MyShifts /></LazyRoute>,
      },
      {
        path: 'holidays',
        element: <LazyRoute><Holidays /></LazyRoute>,
      },
      {
        path: 'packages',
        element: <LazyRoute><Packages /></LazyRoute>,
      },
      {
        path: 'calendar',
        element: <LazyRoute><Calendar /></LazyRoute>,
      },
      {
        path: 'my-appointments',
        element: <LazyRoute><MyAppointments /></LazyRoute>,
      },
      {
        path: 'reports',
        element: <LazyRoute><Reports /></LazyRoute>,
      },
      {
        path: 'reports/prim',
        element: <LazyRoute><PrimReports /></LazyRoute>,
      },
      {
        path: 'reports/customer-analytics',
        element: <LazyRoute><CustomerAnalytics /></LazyRoute>,
      },
      {
        path: 'reports/compensation',
        element: <LazyRoute><CompensationReports /></LazyRoute>,
      },
      {
        path: 'email-settings',
        element: <LazyRoute><EmailSettings /></LazyRoute>,
      },
      {
        path: 'email-template',
        element: <LazyRoute><EmailTemplate /></LazyRoute>,
      },
      {
        path: 'email-history',
        element: <LazyRoute><EmailHistory /></LazyRoute>,
      },
    ],
  },
  {
    path: '*',
    element: <Navigate to="/" replace />,
  },
]);
