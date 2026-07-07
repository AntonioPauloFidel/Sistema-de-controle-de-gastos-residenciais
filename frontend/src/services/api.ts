import type {
  ApiErrorBody,
  CreatePersonPayload,
  CreateTransactionPayload,
  GeneralSummary,
  Person,
  Transaction,
} from "../types";

// URL base da API .NET. Pode ser sobrescrita definindo VITE_API_URL em um
// arquivo .env (útil caso o back-end rode em outra porta/host).
const API_BASE_URL = import.meta.env.VITE_API_URL ?? "http://localhost:5000/api";

/**
 * Extrai a mensagem de erro mais útil possível do corpo de resposta da API.
 * Trata tanto o formato customizado do nosso middleware ({ erro: "..." })
 * quanto o formato padrão de validação do ASP.NET Core ({ errors: {...} }).
 */
function extractErrorMessage(body: ApiErrorBody | undefined, fallback: string): string {
  if (!body) return fallback;
  if (body.erro) return body.erro;
  if (body.errors) {
    const primeiraMensagem = Object.values(body.errors).flat()[0];
    if (primeiraMensagem) return primeiraMensagem;
  }
  return body.title ?? fallback;
}

/** Função auxiliar central para chamadas HTTP à API, com tratamento de erro consistente. */
async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });

  if (!response.ok) {
    let body: ApiErrorBody | undefined;
    try {
      body = (await response.json()) as ApiErrorBody;
    } catch {
      // resposta sem corpo JSON: segue com o fallback genérico
    }
    throw new Error(extractErrorMessage(body, `Erro ${response.status} ao chamar ${path}`));
  }

  // Respostas 204 No Content (ex.: DELETE) não possuem corpo.
  if (response.status === 204) return undefined as T;

  return (await response.json()) as T;
}

export const api = {
  pessoas: {
    listar: () => request<Person[]>("/pessoas"),
    criar: (payload: CreatePersonPayload) =>
      request<Person>("/pessoas", { method: "POST", body: JSON.stringify(payload) }),
    remover: (id: string) => request<void>(`/pessoas/${id}`, { method: "DELETE" }),
  },
  transacoes: {
    listar: () => request<Transaction[]>("/transacoes"),
    criar: (payload: CreateTransactionPayload) =>
      request<Transaction>("/transacoes", { method: "POST", body: JSON.stringify(payload) }),
  },
  resumo: {
    obter: () => request<GeneralSummary>("/resumo"),
  },
};
