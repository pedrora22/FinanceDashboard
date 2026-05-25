import { useState } from 'react'
import { importCsv } from '../api/transactions'
import type { ImportResult } from '../types'

interface Props {
  onImported: () => void
}

const SOURCES = [
  { value: 'nubank', label: 'Nubank' },
]

export function ImportForm({ onImported }: Props) {
  const [source, setSource] = useState('nubank')
  const [file, setFile] = useState<File | null>(null)
  const [loading, setLoading] = useState(false)
  const [result, setResult] = useState<ImportResult | null>(null)
  const [error, setError] = useState<string | null>(null)

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    if (!file) return

    setLoading(true)
    setError(null)
    setResult(null)
    try {
      const r = await importCsv(source, file)
      setResult(r)
      onImported()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Erro desconhecido')
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="import-form">
      <h2>Importar CSV</h2>

      <label>
        Banco:
        <select value={source} onChange={(e) => setSource(e.target.value)}>
          {SOURCES.map((s) => (
            <option key={s.value} value={s.value}>
              {s.label}
            </option>
          ))}
        </select>
      </label>

      <label>
        Arquivo CSV:
        <input
          type="file"
          accept=".csv"
          onChange={(e) => setFile(e.target.files?.[0] ?? null)}
        />
      </label>

      <button type="submit" disabled={!file || loading}>
        {loading ? 'Enviando...' : 'Importar'}
      </button>

      {result && (
        <p className="success">
          Importado: {result.parsed} linhas lidas, {result.saved} salvas ({result.source}).
        </p>
      )}
      {error && <p className="error">Erro: {error}</p>}
    </form>
  )
}
