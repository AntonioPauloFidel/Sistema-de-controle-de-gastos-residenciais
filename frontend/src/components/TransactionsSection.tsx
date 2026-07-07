import { useEffect, useMemo, useState, type FormEvent } from "react";
import { api } from "../services/api";
import type { Person, Transaction, TransactionType } from "../types";
import { formatarMoeda } from "../utils/format";

/**
 * Seção de cadastro de transações (receitas e despesas).
 * Regra de negócio: se a pessoa selecionada for menor de 18 anos, apenas
 * despesas podem ser cadastradas — o formulário já reflete essa restrição
 * na interface, e o back-end também a valida de forma independente.
 */
export function TransactionsSection() {
  const [pessoas, setPessoas] = useState<Person[]>([]);
  const [transacoes, setTransacoes] = useState<Transaction[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);

  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState("");
  const [tipo, setTipo] = useState<TransactionType>("Despesa");
  const [pessoaId, setPessoaId] = useState("");
  const [enviando, setEnviando] = useState(false);

  async function carregarDados() {
    setCarregando(true);
    setErro(null);
    try {
      const [pessoasResp, transacoesResp] = await Promise.all([
        api.pessoas.listar(),
        api.transacoes.listar(),
      ]);
      setPessoas(pessoasResp);
      setTransacoes(transacoesResp);
      // Pré-seleciona a primeira pessoa da lista, se houver, para agilizar o formulário.
      setPessoaId((atual) => atual || pessoasResp[0]?.id || "");
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Não foi possível carregar os dados.");
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    carregarDados();
  }, []);

  const pessoaSelecionada = useMemo(
    () => pessoas.find((p) => p.id === pessoaId),
    [pessoas, pessoaId]
  );
  const pessoaEhMenorDeIdade = pessoaSelecionada ? pessoaSelecionada.idade < 18 : false;

  // Se a pessoa selecionada for menor de idade e "Receita" estiver marcado,
  // força a troca automática para "Despesa" para manter o formulário consistente.
  useEffect(() => {
    if (pessoaEhMenorDeIdade && tipo === "Receita") {
      setTipo("Despesa");
    }
  }, [pessoaEhMenorDeIdade, tipo]);

  async function handleCriar(event: FormEvent) {
    event.preventDefault();
    setErro(null);

    const valorNumero = Number(valor.replace(",", "."));
    if (!descricao.trim()) {
      setErro("Informe a descrição da transação.");
      return;
    }
    if (!pessoaId) {
      setErro("Selecione a pessoa responsável pela transação.");
      return;
    }
    if (!Number.isFinite(valorNumero) || valorNumero <= 0) {
      setErro("Informe um valor maior que zero.");
      return;
    }

    setEnviando(true);
    try {
      await api.transacoes.criar({
        descricao: descricao.trim(),
        valor: valorNumero,
        tipo,
        pessoaId,
      });
      setDescricao("");
      setValor("");
      await carregarDados();
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Não foi possível cadastrar a transação.");
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="section-grid">
      <div className="card">
        <h2>Nova transação</h2>
        {pessoas.length === 0 && !carregando ? (
          <p className="muted">Cadastre uma pessoa antes de lançar transações.</p>
        ) : (
          <form onSubmit={handleCriar} className="form">
            <label className="field">
              <span>Pessoa</span>
              <select value={pessoaId} onChange={(e) => setPessoaId(e.target.value)}>
                <option value="" disabled>
                  Selecione…
                </option>
                {pessoas.map((pessoa) => (
                  <option key={pessoa.id} value={pessoa.id}>
                    {pessoa.nome} ({pessoa.idade} anos)
                  </option>
                ))}
              </select>
            </label>

            <label className="field">
              <span>Descrição</span>
              <input
                type="text"
                value={descricao}
                onChange={(e) => setDescricao(e.target.value)}
                placeholder="Ex.: Supermercado"
                maxLength={300}
              />
            </label>

            <label className="field">
              <span>Valor (R$)</span>
              <input
                type="text"
                inputMode="decimal"
                value={valor}
                onChange={(e) => setValor(e.target.value)}
                placeholder="Ex.: 150,00"
              />
            </label>

            <fieldset className="field">
              <legend>Tipo</legend>
              <div className="radio-group">
                <label className="radio-option">
                  <input
                    type="radio"
                    name="tipo"
                    value="Despesa"
                    checked={tipo === "Despesa"}
                    onChange={() => setTipo("Despesa")}
                  />
                  Despesa
                </label>
                <label className="radio-option">
                  <input
                    type="radio"
                    name="tipo"
                    value="Receita"
                    checked={tipo === "Receita"}
                    disabled={pessoaEhMenorDeIdade}
                    onChange={() => setTipo("Receita")}
                  />
                  Receita
                </label>
              </div>
              {pessoaEhMenorDeIdade && (
                <p className="hint">
                  {pessoaSelecionada?.nome} é menor de idade: apenas despesas podem ser cadastradas.
                </p>
              )}
            </fieldset>

            {erro && <p className="form-error">{erro}</p>}
            <button type="submit" className="btn-primary" disabled={enviando}>
              {enviando ? "Cadastrando…" : "Cadastrar transação"}
            </button>
          </form>
        )}
      </div>

      <div className="card">
        <h2>Transações cadastradas</h2>
        {carregando && <p className="muted">Carregando…</p>}
        {!carregando && transacoes.length === 0 && (
          <p className="muted">Nenhuma transação cadastrada ainda.</p>
        )}
        {!carregando && transacoes.length > 0 && (
          <ul className="list">
            {transacoes.map((transacao) => (
              <li key={transacao.id} className="list-row">
                <div>
                  <span className="list-title">{transacao.descricao}</span>
                  <span className="list-subtitle">{transacao.pessoaNome}</span>
                </div>
                <span
                  className={
                    transacao.tipo === "Receita" ? "valor valor-receita" : "valor valor-despesa"
                  }
                >
                  {transacao.tipo === "Receita" ? "+" : "−"} {formatarMoeda(transacao.valor)}
                </span>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
