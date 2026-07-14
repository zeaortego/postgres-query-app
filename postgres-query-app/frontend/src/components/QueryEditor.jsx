import { useState } from 'react'
import { api } from '../api'
import ResultsTable from './ResultsTable'

export default function QueryEditor({ connections, selectedConnectionId, onSelectConnection, onSaveQuery, initialText, onTextConsumed }) {
  const [text, setText] = useState(initialText || 'SELECT * FROM your_table LIMIT 100;')
  const [result, setResult] = useState(null)
  const [running, setRunning] = useState(false)
  const [saveName, setSaveName] = useState('')

  // Si llega una query nueva desde "cargar" en Saved Queries, la reflejamos.
  if (initialText && initialText !== text && onTextConsumed) {
    setText(initialText)
    onTextConsumed()
  }

  async function handleRun() {
    if (!selectedConnectionId) {
      alert('Elegí una conexión primero (panel de la izquierda).')
      return
    }
    setRunning(true)
    setResult(null)
    try {
      const res = await api.executeQuery({
        connectionProfileId: selectedConnectionId,
        queryText: text,
        maxRows: 500,
      })
      setResult(res)
    } catch (err) {
      setResult({ success: false, error: err.message })
    } finally {
      setRunning(false)
    }
  }

  async function handleSave() {
    if (!saveName.trim()) {
      alert('Poné un nombre para guardar la query.')
      return
    }
    await onSaveQuery({ name: saveName, queryText: text, connectionProfileId: selectedConnectionId })
    setSaveName('')
  }

  return (
    <div className="panel query-panel">
      <h2>Editor de queries</h2>

      <div className="row">
        <select value={selectedConnectionId || ''} onChange={(e) => onSelectConnection(Number(e.target.value) || null)}>
          <option value="">-- elegir conexión --</option>
          {connections.map((c) => (
            <option key={c.id} value={c.id}>{c.name}</option>
          ))}
        </select>
        <button onClick={handleRun} disabled={running}>
          {running ? 'Ejecutando...' : '▶ Ejecutar'}
        </button>
      </div>

      <textarea
        className="sql-editor"
        value={text}
        onChange={(e) => setText(e.target.value)}
        spellCheck={false}
        rows={10}
      />

      <div className="row">
        <input placeholder="Nombre para guardar esta query" value={saveName}
          onChange={(e) => setSaveName(e.target.value)} />
        <button onClick={handleSave}>💾 Guardar</button>
      </div>

      {result && (
        result.success ? (
          <>
            <p className="meta">{result.rowCount} filas · {result.elapsedMs} ms</p>
            <ResultsTable columns={result.columns} rows={result.rows} />
          </>
        ) : (
          <div className="error">{result.error}</div>
        )
      )}
    </div>
  )
}
