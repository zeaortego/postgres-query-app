import { useState } from 'react'
import { api } from '../api'

const emptyForm = { name: '', host: '', port: 5432, database: '', username: '', password: '', useSsl: true }

export default function ConnectionsPanel({ connections, onChanged, selectedId, onSelect }) {
  const [form, setForm] = useState(emptyForm)
  const [editingId, setEditingId] = useState(null)
  const [status, setStatus] = useState({})
  const [error, setError] = useState('')

  function startEdit(conn) {
    setEditingId(conn.id)
    setForm({ ...conn, password: '' })
  }

  function resetForm() {
    setEditingId(null)
    setForm(emptyForm)
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    try {
      const payload = { ...form, port: Number(form.port) }
      if (editingId) {
        await api.updateConnection(editingId, payload)
      } else {
        await api.createConnection(payload)
      }
      resetForm()
      onChanged()
    } catch (err) {
      setError(err.message)
    }
  }

  async function handleDelete(id) {
    if (!confirm('¿Eliminar esta conexión?')) return
    await api.deleteConnection(id)
    if (selectedId === id) onSelect(null)
    onChanged()
  }

  async function handleTest(id) {
    setStatus((s) => ({ ...s, [id]: 'probando...' }))
    try {
      const result = await api.testConnection(id)
      setStatus((s) => ({ ...s, [id]: result.success ? '✅ conectado' : `❌ ${result.error}` }))
    } catch (err) {
      setStatus((s) => ({ ...s, [id]: `❌ ${err.message}` }))
    }
  }

  return (
    <div className="panel">
      <h2>Conexiones</h2>

      <ul className="conn-list">
        {connections.map((c) => (
          <li key={c.id} className={c.id === selectedId ? 'selected' : ''}>
            <div onClick={() => onSelect(c.id)} className="conn-info">
              <strong>{c.name}</strong>
              <span>{c.username}@{c.host}:{c.port}/{c.database}</span>
              {status[c.id] && <small>{status[c.id]}</small>}
            </div>
            <div className="conn-actions">
              <button onClick={() => handleTest(c.id)}>Probar</button>
              <button onClick={() => startEdit(c)}>Editar</button>
              <button onClick={() => handleDelete(c.id)}>Eliminar</button>
            </div>
          </li>
        ))}
        {connections.length === 0 && <li className="empty">No hay conexiones guardadas todavía.</li>}
      </ul>

      <form onSubmit={handleSubmit} className="conn-form">
        <h3>{editingId ? 'Editar conexión' : 'Nueva conexión'}</h3>
        {error && <div className="error">{error}</div>}
        <input placeholder="Nombre (ej: Prod Analytics)" value={form.name}
          onChange={(e) => setForm({ ...form, name: e.target.value })} required />
        <div className="row">
          <input placeholder="Host" value={form.host}
            onChange={(e) => setForm({ ...form, host: e.target.value })} required />
          <input placeholder="Puerto" type="number" value={form.port}
            onChange={(e) => setForm({ ...form, port: e.target.value })} required />
        </div>
        <input placeholder="Base de datos" value={form.database}
          onChange={(e) => setForm({ ...form, database: e.target.value })} required />
        <input placeholder="Usuario" value={form.username}
          onChange={(e) => setForm({ ...form, username: e.target.value })} required />
        <input placeholder={editingId ? 'Contraseña (dejar vacío para no cambiar)' : 'Contraseña'}
          type="password" value={form.password}
          onChange={(e) => setForm({ ...form, password: e.target.value })} />
        <label className="checkbox">
          <input type="checkbox" checked={form.useSsl}
            onChange={(e) => setForm({ ...form, useSsl: e.target.checked })} />
          Usar SSL
        </label>
        <div className="row">
          <button type="submit">{editingId ? 'Guardar cambios' : 'Crear conexión'}</button>
          {editingId && <button type="button" onClick={resetForm}>Cancelar</button>}
        </div>
      </form>
    </div>
  )
}
