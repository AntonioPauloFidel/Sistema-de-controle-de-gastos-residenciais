/**
 * Tipos compartilhados pelo front-end. Espelham exatamente os DTOs expostos
 * pela API .NET (ver backend/ExpenseControl.Api/DTOs), incluindo a convenção
 * camelCase usada pelo serializador JSON padrão do ASP.NET Core.
 */

export type TransactionType = "Receita" | "Despesa";

export interface Person {
  id: string;
  nome: string;
  idade: number;
}

export interface CreatePersonPayload {
  nome: string;
  idade: number;
}

export interface Transaction {
  id: string;
  descricao: string;
  valor: number;
  tipo: TransactionType;
  pessoaId: string;
  pessoaNome: string;
}

export interface CreateTransactionPayload {
  descricao: string;
  valor: number;
  tipo: TransactionType;
  pessoaId: string;
}

export interface PersonSummary {
  pessoaId: string;
  nome: string;
  idade: number;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export interface GeneralSummary {
  pessoas: PersonSummary[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}

/** Formato de erro devolvido pelo middleware de tratamento de exceções da API. */
export interface ApiErrorBody {
  erro?: string;
  title?: string;
  errors?: Record<string, string[]>;
}
