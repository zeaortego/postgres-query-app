import { useEffect, useState } from 'react'
import { api } from './api'
import ConnectionsPanel from './components/ConnectionsPanel'
import QueryEditor from './components/QueryEditor'
import SavedQueriesPanel from './components/SavedQueriesPanel'

export default function App() {
  const [connections, setConnections] = useState([])
  const [queries, setQueries] = useState([])
  const [selectedConnectionId, setSelectedConnectionId] = useState(null)
  const [loadedQueryText, setLoadedQueryText] = useState(null)

  async function refreshConnections() {
    setConnections(await api.getConnections())
  }

  async function refreshQueries() {
    setQueries(await api.getQueries())
  }

  useEffect(() => {
    refreshConnections()
    refreshQueries()
  }, [])

  async function handleSaveQuery(data) {
    await api.createQuery(data)
    refreshQueries()
  }

  function handleLoadQuery(q) {
    setLoadedQueryText(q.queryText)
    if (q.connectionProfileId) setSelectedConnectionId(q.connectionProfileId)
  }

  return (
    <div className="app">
      <header>
        <h1>Postgres Query Tool</h1>
        <p>Ejecutá queries SELECT de solo lectura contra cualquier PostgreSQL, y guardalas para después.</p>
      </header>

      <main className="layout">
        <ConnectionsPanel
          connections={connections}
          onChanged={refreshConnections}
          selectedId={selectedConnectionId}
          onSelect={setSelectedConnectionId}
        />

        <QueryEditor
          connections={connections}
          selectedConnectionId={selectedConnectionId}
          onSelectConnection={setSelectedConnectionId}
          onSaveQuery={handleSaveQuery}
          initialText={loadedQueryText}
          onTextConsumed={() => setLoadedQueryText(null)}
        />

        <SavedQueriesPanel
          queries={queries}
          connections={connections}
          onChanged={refreshQueries}
          onLoad={handleLoadQuery}
        />
      </main>
    </div>
  )
}
