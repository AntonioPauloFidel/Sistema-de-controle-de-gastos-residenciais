import { Fragment, useEffect, useState } from "react";
import { api } from "../services/api";
import type { GeneralSummary, Transaction } from "../types";
import { formatarMoeda } from "../utils/format";

/**
 * Seção de consulta de totais: lista, para cada pessoa, o total de receitas,
 * de despesas e o saldo (receita - despesa); ao final exibe o total geral
 * considerando todas as pessoas cadastradas. Clicar no nome de uma pessoa
 * expande a linha mostrando as transações individuais que compõem os totais.
 */
export function SummarySection() {
  const [resumo, setResumo] = useState<GeneralSummary | null>(null);
  const [transacoes, setTransacoes] = useState<Transaction[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);
  const [pessoaExpandidaId, setPessoaExpandidaId] = useState<string | null>(null);

  async function carregarResumo() {
    setCarregando(true);
    setErro(null);
    try {
      const [resumoResp, transacoesResp] = await Promise.all([
        api.resumo.obter(),
        api.transacoes.listar(),
      ]);
      setResumo(resumoResp);
      setTransacoes(transacoesResp);
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Não foi possível carregar o resumo.");
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    carregarResumo();
  }, []);

  function alternarExpansao(pessoaId: string) {
    setPessoaExpandidaId((atual) => (atual === pessoaId ? null : pessoaId));
  }

  if (carregando) return <p className="muted">Carregando…</p>;
  if (erro) return <p className="form-error">{erro}</p>;
  if (!resumo) return null;

  return (
    <div className="card">
      <h2>Resumo por pessoa</h2>
      {resumo.pessoas.length === 0 ? (
        <p className="muted">Nenhuma pessoa cadastrada ainda.</p>
      ) : (
        <table className="ledger">
          <thead>
            <tr>
              <th>Pessoa</th>
              <th className="num">Receitas</th>
              <th className="num">Despesas</th>
              <th className="num">Saldo</th>
            </tr>
          </thead>
          <tbody>
            {resumo.pessoas.map((pessoa) => {
              const expandida = pessoaExpandidaId === pessoa.pessoaId;
              const transacoesDaPessoa = transacoes.filter(
                (transacao) => transacao.pessoaId === pessoa.pessoaId
              );

              return (
                <Fragment key={pessoa.pessoaId}>
                  <tr>
                    <td>
                      <button
                        type="button"
                        className="link-expand"
                        onClick={() => alternarExpansao(pessoa.pessoaId)}
                        aria-expanded={expandida}
                      >
                        <span className={`expand-caret ${expandida ? "expand-caret-open" : ""}`}>
                          ▸
                        </span>{" "}
                        {pessoa.nome}
                      </button>{" "}
                      <span className="muted">({pessoa.idade} anos)</span>
                    </td>
                    <td className="num valor-receita">{formatarMoeda(pessoa.totalReceitas)}</td>
                    <td className="num valor-despesa">{formatarMoeda(pessoa.totalDespesas)}</td>
                    <td className={`num ${pessoa.saldo >= 0 ? "valor-receita" : "valor-despesa"}`}>
                      {formatarMoeda(pessoa.saldo)}
                    </td>
                  </tr>
                  {expandida && (
                    <tr className="ledger-detail-row">
                      <td colSpan={4}>
                        {transacoesDaPessoa.length === 0 ? (
                          <p className="muted">Nenhuma transação cadastrada para esta pessoa.</p>
                        ) : (
                          <ul className="list">
                            {transacoesDaPessoa.map((transacao) => (
                              <li key={transacao.id} className="list-row">
                                <span className="list-title">{transacao.descricao}</span>
                                <span
                                  className={
                                    transacao.tipo === "Receita"
                                      ? "valor valor-receita"
                                      : "valor valor-despesa"
                                  }
                                >
                                  {transacao.tipo === "Receita" ? "+" : "−"}{" "}
                                  {formatarMoeda(transacao.valor)}
                                </span>
                              </li>
                            ))}
                          </ul>
                        )}
                      </td>
                    </tr>
                  )}
                </Fragment>
              );
            })}
          </tbody>
          <tfoot>
            <tr>
              <td>Total geral</td>
              <td className="num valor-receita">{formatarMoeda(resumo.totalGeralReceitas)}</td>
              <td className="num valor-despesa">{formatarMoeda(resumo.totalGeralDespesas)}</td>
              <td className={`num ${resumo.saldoGeral >= 0 ? "valor-receita" : "valor-despesa"}`}>
                {formatarMoeda(resumo.saldoGeral)}
              </td>
            </tr>
          </tfoot>
        </table>
      )}
    </div>
  );
}
