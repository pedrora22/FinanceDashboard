export interface Transaction {
  id: number
  date: string
  description: string
  amount: number
  category: string | null
  source: string
}

export interface MonthlyTotal {
  month: string
  income: number
  expense: number
  net: number
}

export interface CategoryTotal {
  category: string
  total: number
}

export interface Summary {
  from: string | null
  to: string | null
  totalIncome: number
  totalExpense: number
  net: number
  byMonth: MonthlyTotal[]
  byCategory: CategoryTotal[]
}

export interface ImportResult {
  source: string
  parsed: number
  saved: number
}
