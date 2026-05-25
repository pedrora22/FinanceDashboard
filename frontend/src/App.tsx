import { useCallback, useEffect, useState } from 'react'
import { ImportForm } from './components/ImportForm'
import { MonthlyChart } from './components/MonthlyChart'
import { SummaryCards } from './components/SummaryCards'
import { TransactionsTable } from './components/TransactionsTable'
import { getSummary, listTransactions } from './api/transactions'
import type { Summary, Transaction } from './types'
import './App.css'

function App() {
  const [transactions, setTransactions] = useState<Transaction[]>([])
  const [summary, setSummary] = useState<Summary | null>(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const reload = useCallback(async () => {
    setLoading(true)
    setError(null)
    const [txRes, sumRes] = await Promise.allSettled([listTransactions(), getSummary()])

    const errors: string[] = []

    if (txRes.status === 'fulfilled') {
      setTransactions(txRes.value)
    } else {
      errors.push(`Lista: ${txRes.reason instanceof Error ? txRes.reason.message : String(txRes.reason)}`)
    }

    if (sumRes.status === 'fulfilled') {
      setSummary(sumRes.value)
    } else {
      errors.push(`Resumo: ${sumRes.reason instanceof Error ? sumRes.reason.message : String(sumRes.reason)}`)
    }

    setError(errors.length > 0 ? errors.join(' | ') : null)
    setLoading(false)
  }, [])

  useEffect(() => {
    reload()
  }, [reload])

  return (
    <div className="app">
      <header>
        <h1>Finance Dashboard</h1>
      </header>

      <ImportForm onImported={reload} />

      {error && <p className="error">Erro: {error}</p>}
      {loading && <p>Carregando...</p>}

      {summary && <SummaryCards summary={summary} />}
      {summary && <MonthlyChart data={summary.byMonth} />}

      <section>
        <h2>Transações</h2>
        <TransactionsTable items={transactions} />
      </section>
    </div>
  )
}

export default App
