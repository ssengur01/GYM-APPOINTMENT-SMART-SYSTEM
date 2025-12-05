# Spor Salonu Randevu Sistemi - Frontend

React + TypeScript frontend for the Spor Salonu Randevu Sistemi (Sports Studio Appointment System).

## Features

- **Authentication**: JWT-based authentication with login/logout
- **Multi-tenancy**: Tenant-aware routing and data isolation
- **Role-based Access**: Different views for SuperAdmin, StudioAdmin, Trainer, and Customer
- **Turkish Localization**: Full Turkish language support using i18next
- **Responsive Layout**: Modern layout with navbar and sidebar navigation

## Tech Stack

- React 19
- TypeScript
- Vite
- React Router v6
- Axios
- i18next (Turkish localization)

## Getting Started

### Prerequisites

- Node.js 18+ and npm

### Installation

```bash
npm install
```

### Configuration

Create a `.env` file in the client directory:

```env
VITE_API_BASE_URL=http://localhost:5000/api
```

### Development

```bash
npm run dev
```

The application will be available at `http://localhost:5173`

### Build

```bash
npm run build
```

### Preview Production Build

```bash
npm run preview
```

## Project Structure

```
src/
├── components/
│   ├── Layout/
│   │   ├── MainLayout.tsx    # Main layout wrapper
│   │   ├── Navbar.tsx         # Top navigation bar
│   │   └── Sidebar.tsx        # Side navigation menu
│   └── ProtectedRoute.tsx     # Route protection wrapper
├── contexts/
│   └── AuthContext.tsx        # Authentication context
├── pages/
│   ├── Login.tsx              # Login page
│   └── Dashboard.tsx          # Dashboard page
├── routes/
│   └── index.tsx              # Route configuration
├── config/
│   └── api.ts                 # Axios configuration
├── i18n/
│   ├── config.ts              # i18next configuration
│   └── locales/
│       └── tr.json            # Turkish translations
├── App.tsx                    # Root component
└── main.tsx                   # Entry point
```

## Authentication

The application uses JWT tokens stored in localStorage. The token is automatically attached to all API requests via Axios interceptors.

## Role-Based Navigation

The sidebar menu items are filtered based on the user's role:

- **SuperAdmin**: Tenant management
- **StudioAdmin**: Full access to trainers, customers, rooms, shifts, packages, calendar, appointments, and reports
- **Trainer**: Access to calendar and appointments
- **Customer**: Access to calendar and appointments

## API Integration

All API calls go through the configured Axios instance in `src/config/api.ts`. The base URL is configurable via environment variables.
