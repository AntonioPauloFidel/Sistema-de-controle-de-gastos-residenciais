import { useState } from "react";
import "./App.css";
import { PeopleSection } from "./components/PeopleSection";
import { TransactionsSection } from "./components/TransactionsSection";
import { SummarySection } from "./components/SummarySection";

type Aba = "pessoas" | "transacoes" | "resumo";

const ABAS: { id: Aba; rotulo: string }[] = [
  { id: "pessoas", rotulo: "Pessoas" },
  { id: "transacoes", rotulo: "Transações" },
  { id: "resumo", rotulo: "Resumo" },
];

/**
 * Componente raiz: cabeçalho + navegação por abas. Cada aba é montada sob
 * demanda (renderização condicional), o que naturalmente recarrega os dados
 * da seção sempre que o usuário volta a ela.
 */
function App() {
  const [abaAtiva, setAbaAtiva] = useState<Aba>("pessoas");

  return (
    <div className="app">
      <header className="app-header">
        <div>
          <p className="app-eyebrow">Controle de gastos</p>
          <h1>Livro-caixa da casa</h1>
        </div>
      </header>

      <nav className="tabs">
        {ABAS.map((aba) => (
          <button
            key={aba.id}
            type="button"
            className={aba.id === abaAtiva ? "tab tab-active" : "tab"}
            onClick={() => setAbaAtiva(aba.id)}
          >
            {aba.rotulo}
          </button>
        ))}
      </nav>

      <main className="app-content">
        {abaAtiva === "pessoas" && <PeopleSection />}
        {abaAtiva === "transacoes" && <TransactionsSection />}
        {abaAtiva === "resumo" && <SummarySection />}
      </main>
    </div>
  );
}

export default App;
