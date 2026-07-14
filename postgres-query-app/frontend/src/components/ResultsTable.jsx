function formatCell(value) {
  if (value === null || value === undefined) return <span className="null-value">NULL</span>
  if (typeof value === 'object') return JSON.stringify(value)
  return String(value)
}

export default function ResultsTable({ columns, rows }) {
  if (!columns || columns.length === 0) {
    return <p className="empty">Sin columnas para mostrar.</p>
  }

  return (
    <div className="results-wrapper">
      <table className="results-table">
        <thead>
          <tr>
            {columns.map((col) => <th key={col}>{col}</th>)}
          </tr>
        </thead>
        <tbody>
          {rows.map((row, i) => (
            <tr key={i}>
              {columns.map((col) => <td key={col}>{formatCell(row[col])}</td>)}
            </tr>
          ))}
        </tbody>
      </table>
      {rows.length === 0 && <p className="empty">La query no devolvió filas.</p>}
    </div>
  )
}
