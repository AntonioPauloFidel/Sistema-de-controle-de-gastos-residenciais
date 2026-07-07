import { useEffect, useState, type FormEvent } from "react";
import { api } from "../services/api";
import type { Person } from "../types";

/**
 * Seção de cadastro de pessoas: permite criar, listar e remover pessoas.
 * Ao remover uma pessoa, o back-end apaga automaticamente todas as suas
 * transações (regra de negócio de exclusão em cascata) — por isso pedimos
 * confirmação explícita antes de remover.
 */
export function PeopleSection() {
  const [pessoas, setPessoas] = useState<Person[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);

  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState("");
  const [enviando, setEnviando] = useState(false);

  async function carregarPessoas() {
    setCarregando(true);
    setErro(null);
    try {
      setPessoas(await api.pessoas.listar());
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Não foi possível carregar as pessoas.");
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    carregarPessoas();
  }, []);

  async function handleCriar(event: FormEvent) {
    event.preventDefault();
    setErro(null);

    const idadeNumero = Number(idade);
    if (!nome.trim()) {
      setErro("Informe o nome da pessoa.");
      return;
    }
    if (!Number.isInteger(idadeNumero) || idadeNumero < 0) {
      setErro("Informe uma idade válida.");
      return;
    }

    setEnviando(true);
    try {
      await api.pessoas.criar({ nome: nome.trim(), idade: idadeNumero });
      setNome("");
      setIdade("");
      await carregarPessoas();
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Não foi possível cadastrar a pessoa.");
    } finally {
      setEnviando(false);
    }
  }

  async function handleRemover(pessoa: Person) {
    const confirmado = window.confirm(
      `Remover "${pessoa.nome}"? Todas as transações dessa pessoa também serão apagadas.`
    );
    if (!confirmado) return;

    setErro(null);
    try {
      await api.pessoas.remover(pessoa.id);
      await carregarPessoas();
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Não foi possível remover a pessoa.");
    }
  }

  return (
    <div className="section-grid">
      <div className="card">
        <h2>Nova pessoa</h2>
        <form onSubmit={handleCriar} className="form">
          <label className="field">
            <span>Nome</span>
            <input
              type="text"
              value={nome}
              onChange={(e) => setNome(e.target.value)}
              placeholder="Ex.: Maria Silva"
              maxLength={200}
            />
          </label>
          <label className="field">
            <span>Idade</span>
            <input
              type="number"
              value={idade}
              onChange={(e) => setIdade(e.target.value)}
              placeholder="Ex.: 32"
              min={0}
              max={130}
            />
          </label>
          {erro && <p className="form-error">{erro}</p>}
          <button type="submit" className="btn-primary" disabled={enviando}>
            {enviando ? "Cadastrando…" : "Cadastrar pessoa"}
          </button>
        </form>
      </div>

      <div className="card">
        <h2>Pessoas cadastradas</h2>
        {carregando && <p className="muted">Carregando…</p>}
        {!carregando && pessoas.length === 0 && (
          <p className="muted">Nenhuma pessoa cadastrada ainda.</p>
        )}
        {!carregando && pessoas.length > 0 && (
          <ul className="list">
            {pessoas.map((pessoa) => (
              <li key={pessoa.id} className="list-row">
                <div>
                  <span className="list-title">{pessoa.nome}</span>
                  <span className="list-subtitle">
                    {pessoa.idade} anos
                    {pessoa.idade < 18 && <span className="tag tag-warning">menor de idade</span>}
                  </span>
                </div>
                <button
                  type="button"
                  className="btn-danger-outline"
                  onClick={() => handleRemover(pessoa)}
                >
                  Remover
                </button>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
