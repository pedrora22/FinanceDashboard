import type { Summary } from '../types'

interface Props {
  summary: Summary
}

const currency = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
})

export function SummaryCards({ summary }: Props) {
  return (
    <div className="cards">
      <div className="card pos">
        <span className="label">Receitas</span>
        <span className="value">{currency.format(summary.totalIncome)}</span>
      </div>
      <div className="card neg">
        <span className="label">Despesas</span>
        <span className="value">{currency.format(summary.totalExpense)}</span>
      </div>
      <div className={`card ${summary.net >= 0 ? 'pos' : 'neg'}`}>
        <span className="label">Saldo</span>
        <span className="value">{currency.format(summary.net)}</span>
      </div>
    </div>
  )
}
