const BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000'

async function request(path, options = {}) {
  const res = await fetch(`${BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  })
  if (!res.ok && res.status !== 200) {
    let message = `Error ${res.status}`
    try {
      const body = await res.json()
      message = body.error || body.title || JSON.stringify(body)
    } catch {
      // respuesta sin cuerpo JSON
    }
    throw new Error(message)
  }
  if (res.status === 204) return null
  return res.json()
}

export const api = {
  // Conexiones
  getConnections: () => request('/api/connections'),
  createConnection: (data) => request('/api/connections', { method: 'POST', body: JSON.stringify(data) }),
  updateConnection: (id, data) => request(`/api/connections/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deleteConnection: (id) => request(`/api/connections/${id}`, { method: 'DELETE' }),
  testConnection: (id) => request(`/api/connections/${id}/test`, { method: 'POST' }),

  // Queries guardadas
  getQueries: () => request('/api/queries'),
  createQuery: (data) => request('/api/queries', { method: 'POST', body: JSON.stringify(data) }),
  updateQuery: (id, data) => request(`/api/queries/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deleteQuery: (id) => request(`/api/queries/${id}`, { method: 'DELETE' }),

  // Ejecución
  executeQuery: (data) => request('/api/queries/execute', { method: 'POST', body: JSON.stringify(data) }),
}
