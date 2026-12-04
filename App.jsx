import { useEffect, useState } from 'react';

const API = import.meta.env.VITE_API_URL || 'http://localhost:5000';

export default function App() {
  const [events, setEvents] = useState([]);
  const [token, setToken] = useState(localStorage.getItem('token') || '');
  const [role, setRole] = useState(localStorage.getItem('role') || '');
  const [message, setMessage] = useState('');
  const [email, setEmail] = useState('organiser@eventsphere.local');
  const [password, setPassword] = useState('Organiser@12345');
  const [form, setForm] = useState({ title: '', description: '', venue: 'Bhopal', date: '', capacity: 50, isPublished: true });

  async function loadEvents() {
    try {
      const res = await fetch(`${API}/api/events`);
      const data = await res.json();
      if (!res.ok) throw new Error(data.message || 'Could not load events');
      setEvents(data);
    } catch (e) { setMessage(`${e.message}. Check that the API is running and VITE_API_URL is correct.`); }
  }

  useEffect(() => { loadEvents(); }, []);

  async function login(e) {
    e.preventDefault(); setMessage('');
    try {
      const res = await fetch(`${API}/api/auth/login`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password })
      });
      const data = await res.json();
      if (!res.ok) throw new Error(typeof data === 'string' ? data : JSON.stringify(data));
      setToken(data.token); setRole(data.roles?.[0] || '');
      localStorage.setItem('token', data.token); localStorage.setItem('role', data.roles?.[0] || '');
      setMessage(`Logged in as ${data.fullName} (${(data.roles || []).join(', ')})`);
    } catch (e) { setMessage(e.message); }
  }

  async function book(eventId) {
    if (!token) { setMessage('Please log in as a Participant before booking.'); return; }
    try {
      const res = await fetch(`${API}/api/bookings/${eventId}`, {
        method: 'POST', headers: { Authorization: `Bearer ${token}` }
      });
      const data = await res.json();
      if (!res.ok) throw new Error(data.message || JSON.stringify(data));
      setMessage(data.message || 'Booking confirmed.'); loadEvents();
    } catch (e) { setMessage(e.message); }
  }

  async function createEvent(e) {
    e.preventDefault();
    try {
      const res = await fetch(`${API}/api/events`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` },
        body: JSON.stringify({ ...form, capacity: Number(form.capacity), date: new Date(form.date).toISOString() })
      });
      if (!res.ok) { const t = await res.text(); throw new Error(t); }
      setMessage('Event created successfully.'); setForm({ title: '', description: '', venue: 'Bhopal', date: '', capacity: 50, isPublished: true });
      loadEvents();
    } catch (e) { setMessage(e.message); }
  }

  function logout() {
    setToken(''); setRole(''); localStorage.removeItem('token'); localStorage.removeItem('role'); setMessage('Logged out.');
  }

  return <div className="page">
    <header><div><p className="eyebrow">XYZ EVENTS PVT LTD</p><h1>EventSphere <span>360</span></h1><p>Discover. Register. Experience.</p></div><button className="outline" onClick={logout}>Logout</button></header>
    {message && <div className="message">{message}</div>}
    <section className="panel">
      <h2>Login</h2>
      <p className="muted">Use the seeded organiser account to create events, or register a participant through Postman.</p>
      <form className="login" onSubmit={login}>
        <input type="email" value={email} onChange={e=>setEmail(e.target.value)} placeholder="Email" required />
        <input type="password" value={password} onChange={e=>setPassword(e.target.value)} placeholder="Password" required />
        <button>Login</button>
      </form>
      {token && <p className="muted">Signed in role: <b>{role}</b></p>}
    </section>
    {['Admin','Organiser'].includes(role) && <section className="panel">
      <h2>Create Event</h2>
      <form className="event-form" onSubmit={createEvent}>
        <input placeholder="Event title" required value={form.title} onChange={e=>setForm({...form,title:e.target.value})}/>
        <input placeholder="Venue" required value={form.venue} onChange={e=>setForm({...form,venue:e.target.value})}/>
        <textarea placeholder="Description" value={form.description} onChange={e=>setForm({...form,description:e.target.value})}/>
        <input type="datetime-local" required value={form.date} onChange={e=>setForm({...form,date:e.target.value})}/>
        <input type="number" min="1" required value={form.capacity} onChange={e=>setForm({...form,capacity:e.target.value})}/>
        <button>Create event</button>
      </form>
    </section>}
    <section><div className="section-title"><div><p className="eyebrow">UPCOMING</p><h2>Explore Events</h2></div><button className="outline" onClick={loadEvents}>Refresh</button></div>
      <div className="cards">{events.map(ev=><article className="event-card" key={ev.id}>
        <div className="event-top"><span>EVENT #{ev.id}</span><span>{ev.availableSeats} seats left</span></div>
        <h3>{ev.title}</h3><p>{ev.description}</p><p>📍 {ev.venue}</p><p>📅 {new Date(ev.date).toLocaleString()}</p>
        <button onClick={()=>book(ev.id)}>Book this event</button>
      </article>)}</div>
    </section>
    <footer>© 2026 EventSphere 360 · Smart Event Management Platform</footer>
  </div>;
}
