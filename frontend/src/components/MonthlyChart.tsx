import {
  Bar,
  BarChart,
  CartesianGrid,
  Legend,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import type { MonthlyTotal } from '../types'

interface Props {
  data: MonthlyTotal[]
}

export function MonthlyChart({ data }: Props) {
  if (data.length === 0) return null

  const chartData = data.map((m) => ({
    month: m.month,
    Receita: m.income,
    Despesa: Math.abs(m.expense),
  }))

  return (
    <div className="chart">
      <h2>Receita vs Despesa por mês</h2>
      <ResponsiveContainer width="100%" height={300}>
        <BarChart data={chartData}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey="month" />
          <YAxis />
          <Tooltip />
          <Legend />
          <Bar dataKey="Receita" fill="#2e7d32" />
          <Bar dataKey="Despesa" fill="#c62828" />
        </BarChart>
      </ResponsiveContainer>
    </div>
  )
}
