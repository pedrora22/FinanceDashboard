import type { Transaction } from '../types'

interface Props {
  items: Transaction[]
}

const currency = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
})

export function TransactionsTable({ items }: Props) {
  if (items.length === 0) {
    return <p className="empty">Nenhuma transação ainda. Importe um CSV.</p>
  }

  return (
    <table className="tx-table">
      <thead>
        <tr>
          <th>Data</th>
          <th>Descrição</th>
          <th>Categoria</th>
          <th>Fonte</th>
          <th className="num">Valor</th>
        </tr>
      </thead>
      <tbody>
        {items.map((t) => (
          <tr key={t.id}>
            <td>{t.date}</td>
            <td>{t.description}</td>
            <td>{t.category ?? '—'}</td>
            <td>{t.source}</td>
            <td className={`num ${t.amount < 0 ? 'neg' : 'pos'}`}>
              {currency.format(t.amount)}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
