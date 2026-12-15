import { Link, NavLink, Route, Routes } from "react-router-dom";
import { useAuth } from "./auth.jsx";
import Home from "./pages/Home.jsx";
import Events from "./pages/Events.jsx";
import EventDetail from "./pages/EventDetail.jsx";
import Login from "./pages/Login.jsx";
import Register from "./pages/Register.jsx";
import MyBookings from "./pages/MyBookings.jsx";
import Manage from "./pages/Manage.jsx";
import EventForm from "./pages/EventForm.jsx";
import Attendees from "./pages/Attendees.jsx";
import Admin from "./pages/Admin.jsx";

export default function App() {
  const { user, isLoggedIn, hasRole, logout } = useAuth();
  return (
    <>
      <header className="nav">
        <Link to="/" className="brand">EventHub</Link>
        <nav>
          <NavLink to="/events">Events</NavLink>
          {isLoggedIn && <NavLink to="/my-bookings">My bookings</NavLink>}
          {hasRole("Admin", "Organiser") && <NavLink to="/manage">Manage events</NavLink>}
          {hasRole("Admin") && <NavLink to="/admin">Admin</NavLink>}
        </nav>
        <div className="nav-right">
          {isLoggedIn ? (
            <>
              <span className="who">
                {user.fullName} <small>({user.roles.join(", ")})</small>
              </span>
              <button className="btn ghost" onClick={logout}>Log out</button>
            </>
          ) : (
            <>
              <Link className="btn ghost" to="/login">Log in</Link>
              <Link className="btn" to="/register">Sign up</Link>
            </>
          )}
        </div>
      </header>
      <main className="container">
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/events" element={<Events />} />
          <Route path="/events/:id" element={<EventDetail />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/my-bookings" element={<MyBookings />} />
          <Route path="/manage" element={<Manage />} />
          <Route path="/manage/new" element={<EventForm />} />
          <Route path="/manage/:id/edit" element={<EventForm />} />
          <Route path="/manage/:id/attendees" element={<Attendees />} />
          <Route path="/admin" element={<Admin />} />
          <Route path="*" element={<p>Page not found.</p>} />
        </Routes>
      </main>
    </>
  );
}