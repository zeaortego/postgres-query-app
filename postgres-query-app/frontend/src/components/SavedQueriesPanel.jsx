import { api } from '../api'

export default function SavedQueriesPanel({ queries, connections, onChanged, onLoad }) {
  function connectionName(id) {
    return connections.find((c) => c.id === id)?.name || '(sin conexión)'
  }

  async function handleDelete(id) {
    if (!confirm('¿Eliminar esta query guardada?')) return
    await api.deleteQuery(id)
    onChanged()
  }

  return (
    <div className="panel">
      <h2>Queries guardadas</h2>
      <ul className="saved-list">
        {queries.map((q) => (
          <li key={q.id}>
            <div className="saved-info">
              <strong>{q.name}</strong>
              <small>{connectionName(q.connectionProfileId)}</small>
              <pre>{q.queryText}</pre>
            </div>
            <div className="saved-actions">
              <button onClick={() => onLoad(q)}>Cargar</button>
              <button onClick={() => handleDelete(q.id)}>Eliminar</button>
            </div>
          </li>
        ))}
        {queries.length === 0 && <li className="empty">Todavía no guardaste ninguna query.</li>}
      </ul>
    </div>
  )
}
