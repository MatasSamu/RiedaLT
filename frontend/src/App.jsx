import { useEffect, useState } from "react";

import {
  BrowserRouter,
  Routes,
  Route,
  Navigate,
  useLocation,
} from "react-router-dom";

import { restoreSession } from "./services/authService";

import Home from "./pages/Home";
import Cars from "./pages/Cars";
import EmployeeCars from "./pages/EmployeeCars";
import AdminDiscountCodes from "./pages/AdminDiscountCodes";
import Reservations from "./pages/ReservationPage/Reservations";
import ReservationDetails from "./pages/ReservationPage/ReservationDetails";
import ReservationForm from "./pages/ReservationPage/ReservationForm";
import ReservationEdit from "./pages/ReservationPage/ReservationEdit";
import Registration from "./pages/Registration";
import CarDetails from "./pages/CarSearchPage/CarDetails";
import CarComparison from "./pages/CarSearchPage/CarComparison";
import Navbar from "./components/NavBar";
import LoginPage from "./pages/LoginPage";
import Reviews from "./pages/ReviewsPage/Reviews";
import AdminUsers from "./pages/AdminUsersPage/AdminUsers";
import Payment from "./pages/PaymentPage/Payment";
import Account from "./pages/AccountPage/Account";
import ReportsList from "./pages/ReportsPage/ReportsList";
import ReportGeneration from "./pages/ReportsPage/ReportGeneration";
import Newsletters from "./pages/NewsletterPage/Newsletters";
import NewsletterForm from "./pages/NewsletterPage/NewsletterForm";

import "./App.css";

function RequireAuth({ user, role, children }) {
  const location = useLocation();

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location }} />;
  }

  if (role && user.role !== role) {
    return <Navigate to="/" replace />;
  }

  return children;
}

function App() {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    restoreSession()
      .then(setUser)
      .catch((error) => setError(error.message))
      .finally(() => setLoading(false));
  }, []);

  if (loading) {
    return <p>Tikrinama prisijungimo sesija...</p>;
  }

  if (error) {
    return (
      <main>
        <p>Nepavyko prisijungti prie serverio: {error}</p>

        <button onClick={() => window.location.reload()}>
          Bandyti dar kartą
        </button>
      </main>
    );
  }

  return (
    <BrowserRouter>
      <Navbar user={user} onAuthChange={setUser} />

      <Routes>
        <Route path="/" element={<Home />} />

        <Route path="/cars" element={<Cars />} />

        <Route path="/cars/compare" element={<CarComparison />} />

        <Route path="/cars/:id" element={<CarDetails />} />

        <Route path="/register" element={<Registration />} />

        <Route path="/login" element={<LoginPage onAuthChange={setUser} />} />

        <Route
          path="/reservations"
          element={
            <RequireAuth user={user} role="customer">
              <Reservations />
            </RequireAuth>
          }
        />

        <Route
          path="/reservations/:id"
          element={
            <RequireAuth user={user} role="customer">
              <ReservationDetails />
            </RequireAuth>
          }
        />

        <Route
          path="/reservations/new"
          element={
            <RequireAuth user={user} role="customer">
              <ReservationForm />
            </RequireAuth>
          }
        />

        <Route
          path="/reservations/:id/edit"
          element={
            <RequireAuth user={user} role="customer">
              <ReservationEdit />
            </RequireAuth>
          }
        />

        <Route
          path="/employee/cars"
          element={
            <RequireAuth user={user} role="employee">
              <EmployeeCars />
            </RequireAuth>
          }
        />

        <Route
          path="/admin/discount-codes"
          element={
            <RequireAuth user={user} role="admin">
              <AdminDiscountCodes />
            </RequireAuth>
          }
        />

        <Route
          path="/admin/users"
          element={
            <RequireAuth user={user} role="admin">
              <AdminUsers />
            </RequireAuth>
          }
        />

        <Route
          path="/account"
          element={
            <RequireAuth user={user}>
              <Account user={user} onAuthChange={setUser} />
            </RequireAuth>
          }
        />

        <Route
          path="/admin/reports"
          element={
            <RequireAuth user={user} role="admin">
              <ReportsList />
            </RequireAuth>
          }
        />

        <Route
          path="/admin/reports/generate"
          element={
            <RequireAuth user={user} role="admin">
              <ReportGeneration />
            </RequireAuth>
          }
        />

        <Route path="/newsletters" element={<Newsletters user={user} />} />

        <Route
          path="/newsletters/new"
          element={
            <RequireAuth user={user} role="admin">
              <NewsletterForm />
            </RequireAuth>
          }
        />

        <Route
          path="/newsletters/:id/edit"
          element={
            <RequireAuth user={user} role="admin">
              <NewsletterForm key="edit" />
            </RequireAuth>
          }
        />

        <Route path="/reviews" element={<Reviews />} />

        <Route
          path="/payment"
          element={
            <RequireAuth user={user} role="customer">
              <Payment />
            </RequireAuth>
          }
        />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
