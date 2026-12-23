import React, { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter, NavLink, Route, Routes } from 'react-router-dom';
import axios from 'axios';
import './style.css';

const api = axios.create({ baseURL: '/api' });
api.interceptors.request.use(c => { const t = localStorage.getItem('token'); if (t) c.headers.Authorization = `Bearer ${t}`; return c; });
api.interceptors.response.use(r => r, e => { if (e.response?.status === 401) { localStorage.clear(); location.href = '/'; } return Promise.reject(e); });
const why = e => e.response?.data?.message || (e.response?.status === 403 ? 'Your role cannot do this.' : 'Request failed. Is the API running?');

const pages = {
  customers: ['Customers', [['name', 'Name'], ['phone', 'Phone'], ['email', 'Email', 'email']]],
  vehicles: ['Vehicles', [['registration', 'Registration'], ['customerId', 'Owner', 'customers'], ['brand', 'Brand'], ['model', 'Model'], ['year', 'Year', 'number'], ['vin', 'VIN']]],
  mechanics: ['Mechanics', [['name', 'Name'], ['specialization', 'Specialization'], ['status', 'Availability', ['Available', 'Busy', 'OnLeave']]]],
  appointments: ['Appointments', [['startsAt', 'Date and time', 'datetime-local'], ['vehicleId', 'Vehicle', 'vehicles'], ['service', 'Service'], ['mechanicId', 'Mechanic', 'mechanics'], ['status', 'Status', ['Booked', 'InProgress', 'Completed', 'Cancelled']]]],
  repairs: ['Repairs', [['vehicleId', 'Vehicle', 'vehicles'], ['description', 'Work'], ['parts', 'Spare parts'], ['mechanicId', 'Mechanic', 'mechanics'], ['status', 'Status', ['Pending', 'InProgress', 'Completed']]]],
  invoices: ['Invoices', [['date', 'Date', 'date'], ['repairId', 'Repair', 'repairs'], ['labour', 'Labour (€)', 'number'], ['partsCost', 'Parts (€)', 'number'], ['status', 'Payment', ['Unpaid', 'Paid']]]],
};
const optional = ['email', 'vin', 'parts', 'mechanicId'];
const label = (r, x) => !x ? '—' : r === 'vehicles' ? x.registration : r === 'repairs' ? `#${x.id} ${x.description}` : x.name;
const euro = n => new Intl.NumberFormat('de-DE', { style: 'currency', currency: 'EUR' }).format(n);

function useData(names) {
  const [data, set] = useState(null), [error, setError] = useState('');
  const load = () => Promise.all(names.map(n => api.get('/' + n))).then(r => set(Object.fromEntries(names.map((n, i) => [n, r[i].data])))).catch(e => setError(why(e)));
  useEffect(() => { load(); }, []);
  return [data, load, error];
}

function Resource({ name }) {
  const [title, fields] = pages[name];
  const [data, load, loadError] = useData([name, ...fields.map(f => f[2]).filter(t => pages[t])]);
  const [q, setQ] = useState(''), [edit, setEdit] = useState(null), [error, setError] = useState(''), [page, setPage] = useState(0), [sort, setSort] = useState(null);
  if (!data) return <p>{loadError || 'Loading…'}</p>;
  const spaced = s => s.replace(/(?<=[a-z])(?=[A-Z])/, ' ');
  const text = (row, [k, , t]) => pages[t] ? label(t, data[t].find(x => x.id === row[k])) : String(row[k] ?? '—').replace(k === 'startsAt' || k === 'date' ? 'T' : /(?<=^(In|On))(?=[A-Z])/, ' ').slice(0, 60);
  let rows = data[name].filter(r => fields.map(f => text(r, f)).join(' ').toLowerCase().includes(q.toLowerCase()));
  if (sort) rows = [...rows].sort((a, b) => text(a, sort).localeCompare(text(b, sort), undefined, { numeric: true }));
  const last = Math.max(0, Math.ceil(rows.length / 10) - 1), at = Math.min(page, last);
  const save = async e => {
    e.preventDefault();
    const body = Object.fromEntries(new FormData(e.target));
    fields.forEach(([k, , t]) => { if (body[k] === '') body[k] = null; else if (t === 'number' || pages[t]) body[k] = Number(body[k]); });
    try { await (edit.id ? api.put(`/${name}/${edit.id}`, body) : api.post('/' + name, body)); setEdit(null); load(); }
    catch (x) { setError(why(x)); }
  };
  const remove = async id => { if (confirm('Delete this record?')) try { await api.delete(`/${name}/${id}`); load(); setError(''); } catch (x) { setError(why(x)); } };
  return <>
    <header><h1>{title}</h1><button onClick={() => { setError(''); setEdit({}); }}>Add new</button></header>
    <input type="search" placeholder={`Search ${title.toLowerCase()}`} value={q} onChange={e => { setQ(e.target.value); setPage(0); }} />
    {error && !edit && <p className="error">{error}</p>}
    <div className="panel scroll"><table><thead><tr>{fields.map(f => <th key={f[0]} onClick={() => setSort(f)}>{f[1]}</th>)}<th /></tr></thead>
      <tbody>{rows.slice(at * 10, at * 10 + 10).map(r => <tr key={r.id}>{fields.map(f => <td key={f[0]}><span className={f[0] === 'status' ? 'badge ' + r.status.replace(' ', '') : f[0] === 'registration' || f[2] === 'vehicles' ? 'plate' : ''}>{text(r, f)}</span></td>)}
        <td><button className="link" onClick={() => { setError(''); setEdit(r); }}>Edit</button><button className="link" onClick={() => remove(r.id)}>Delete</button></td></tr>)}</tbody></table>
      {!rows.length && <p>Nothing here yet. Use “Add new” to create a record.</p>}</div>
    <p><button className="link" disabled={!at} onClick={() => setPage(at - 1)}>Previous</button> Page {at + 1} of {last + 1} <button className="link" disabled={at === last} onClick={() => setPage(at + 1)}>Next</button></p>
    {edit && <div className="overlay"><form className="panel" onSubmit={save}><h2>{edit.id ? 'Edit record' : 'New record'}</h2>
      {fields.map(([k, l, t = 'text']) => <label key={k}>{l}{Array.isArray(t) || pages[t]
        ? <select name={k} defaultValue={edit[k] ?? (Array.isArray(t) ? t[0] : '')} required={!optional.includes(k)}>{pages[t] ? <><option value="">Select</option>{data[t].map(x => <option key={x.id} value={x.id}>{label(t, x)}</option>)}</> : t.map(o => <option key={o} value={o}>{spaced(o)}</option>)}</select>
        : <input name={k} type={t} step={t === 'number' ? 'any' : undefined} defaultValue={t === 'date' ? edit[k]?.slice(0, 10) : edit[k] ?? ''} required={!optional.includes(k)} />}</label>)}
      {error && <p className="error">{error}</p>}
      <button>Save</button> <button type="button" className="link" onClick={() => setEdit(null)}>Cancel</button></form></div>}
  </>;
}

function Dashboard() {
  const [d, , error] = useData(['customers', 'vehicles', 'appointments', 'repairs', 'invoices']);
  if (!d) return <p>{error || 'Loading…'}</p>;
  const day = x => new Date(x).toDateString();
  const today = d.appointments.filter(a => day(a.startsAt) === new Date().toDateString());
  const months = [5, 4, 3, 2, 1, 0].map(i => { const m = new Date(); m.setDate(1); m.setMonth(m.getMonth() - i);
    return [m.toLocaleString('en', { month: 'short' }), d.invoices.filter(v => v.status === 'Paid' && new Date(v.date).getMonth() === m.getMonth() && new Date(v.date).getFullYear() === m.getFullYear()).reduce((s, v) => s + v.total, 0)]; });
  const max = Math.max(1, ...months.map(m => m[1]));
  const stats = [['Customers', d.customers.length], ['Vehicles', d.vehicles.length], ['Appointments today', today.length], ['Pending repairs', d.repairs.filter(r => r.status !== 'Completed').length], ['Completed repairs', d.repairs.filter(r => r.status === 'Completed').length], ['Revenue this month', euro(months[5][1])]];
  return <><h1>Workshop overview</h1>
    <div className="stats">{stats.map(([l, v]) => <div className="panel" key={l}><b>{v}</b>{l}</div>)}</div>
    <div className="two"><section className="panel"><h2>Paid revenue, last 6 months</h2><div className="chart">{months.map(([m, v]) => <div key={m} title={euro(v)}><i style={{ height: v / max * 160 }} />{m}</div>)}</div></section>
      <section className="panel"><h2>Today’s bay schedule</h2>{today.sort((a, b) => a.startsAt.localeCompare(b.startsAt)).map(a => <p key={a.id}><b>{a.startsAt.slice(11, 16)}</b> {a.service} <span className="badge">{a.status.replace('InP', 'In p')}</span></p>)}{!today.length && <p>No appointments today.</p>}</section></div></>;
}

function Login() {
  const [isNew, setNew] = useState(false), [error, setError] = useState('');
  const submit = async e => { e.preventDefault(); try {
    const { data } = await api.post('/auth/' + (isNew ? 'register' : 'login'), Object.fromEntries(new FormData(e.target)));
    Object.entries(data).forEach(([k, v]) => localStorage.setItem(k, v)); location.href = '/';
  } catch (x) { setError(why(x)); } };
  return <div className="login"><form className="panel" onSubmit={submit}><h1>AutoCare</h1><p>Workshop service management</p>
    {isNew && <label>Name<input name="name" required /></label>}
    <label>Email<input name="email" type="email" required /></label>
    <label>Password<input name="password" type="password" minLength="8" required /></label>
    {error && <p className="error">{error}</p>}
    <button>{isNew ? 'Create account' : 'Sign in'}</button> <button type="button" className="link" onClick={() => setNew(!isNew)}>{isNew ? 'I have an account' : 'Register'}</button></form></div>;
}

function App() {
  if (!localStorage.getItem('token')) return <Login />;
  return <div className="shell"><nav><strong>AutoCare</strong><NavLink to="/">Dashboard</NavLink>{Object.entries(pages).map(([k, p]) => <NavLink key={k} to={'/' + k}>{p[0]}</NavLink>)}
    <small>{localStorage.getItem('name')}<br />{localStorage.getItem('role')}</small><button className="link" onClick={() => { localStorage.clear(); location.href = '/'; }}>Sign out</button></nav>
    <main><Routes><Route path="/" element={<Dashboard />} />{Object.keys(pages).map(k => <Route key={k} path={k} element={<Resource key={k} name={k} />} />)}</Routes></main></div>;
}
createRoot(document.getElementById('root')).render(<BrowserRouter><App /></BrowserRouter>);
