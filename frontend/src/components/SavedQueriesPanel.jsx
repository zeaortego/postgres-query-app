import { useState } from 'react'
import { api } from '../api'

export default function SavedQueriesPanel({ queries, connections, onChanged, onLoad }) {
  const [editingId, setEditingId] = useState(null)
  const [editForm, setEditForm] = useState({ name: '', queryText: '', connectionProfileId: '' })
  const [error, setError] = useState('')

  function connectionName(id) {
    return connections.find((c) => c.id === id)?.name || '(sin conexión)'
  }

  async function handleDelete(id) {
    if (!confirm('¿Eliminar esta query guardada?')) return
    await api.deleteQuery(id)
    onChanged()
  }

  function startEdit(q) {
    setEditingId(q.id)
    setError('')
    setEditForm({
      name: q.name,
      queryText: q.queryText,
      connectionProfileId: q.connectionProfileId ?? '',
    })
  }

  function cancelEdit() {
    setEditingId(null)
    setError('')
  }

  async function handleUpdate(id) {
    if (!editForm.name.trim() || !editForm.queryText.trim()) {
      setError('Nombre y query son obligatorios.')
      return
    }
    try {
      await api.updateQuery(id, {
        name: editForm.name,
        queryText: editForm.queryText,
        connectionProfileId: editForm.connectionProfileId ? Number(editForm.connectionProfileId) : null,
      })
      setEditingId(null)
      onChanged()
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="panel">
      <h2>Queries guardadas</h2>
      <ul className="saved-list">
        {queries.map((q) => (
          <li key={q.id}>
            {editingId === q.id ? (
              <div className="saved-edit-form">
                {error && <div className="error">{error}</div>}
                <input
                  value={editForm.name}
                  onChange={(e) => setEditForm({ ...editForm, name: e.target.value })}
                  placeholder="Nombre"
                />
                <select
                  value={editForm.connectionProfileId}
                  onChange={(e) => setEditForm({ ...editForm, connectionProfileId: e.target.value })}
                >
                  <option value="">-- sin conexión asociada --</option>
                  {connections.map((c) => (
                    <option key={c.id} value={c.id}>{c.name}</option>
                  ))}
                </select>
                <textarea
                  className="sql-editor"
                  rows={5}
                  value={editForm.queryText}
                  onChange={(e) => setEditForm({ ...editForm, queryText: e.target.value })}
                  spellCheck={false}
                />
                <div className="saved-actions">
                  <button onClick={() => handleUpdate(q.id)}>💾 Guardar cambios</button>
                  <button onClick={cancelEdit}>Cancelar</button>
                </div>
              </div>
            ) : (
              <>
                <div className="saved-info">
                  <strong>{q.name}</strong>
                  <small>{connectionName(q.connectionProfileId)}</small>
                  <pre>{q.queryText}</pre>
                </div>
                <div className="saved-actions">
                  <button onClick={() => onLoad(q)}>Cargar</button>
                  <button onClick={() => startEdit(q)}>Editar</button>
                  <button onClick={() => handleDelete(q.id)}>Eliminar</button>
                </div>
              </>
            )}
          </li>
        ))}
        {queries.length === 0 && <li className="empty">Todavía no guardaste ninguna query.</li>}
      </ul>
    </div>
  )
}
