import { api } from './client'
import type { ImportResult, Summary, Transaction } from '../types'

export async function importCsv(source: string, file: File): Promise<ImportResult> {
  const form = new FormData()
  form.append('file', file)
  const { data } = await api.post<ImportResult>('/transactions/import', form, {
    params: { source },
  })
  return data
}

export async function listTransactions(): Promise<Transaction[]> {
  const { data } = await api.get<Transaction[]>('/transactions/')
  return data
}

export async function getSummary(): Promise<Summary> {
  const { data } = await api.get<Summary>('/transactions/summary')
  return data
}
