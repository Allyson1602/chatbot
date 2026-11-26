const queue = [
  { id: "H-1001", priority: "Emergência", patient: "Paciente aguardando atendimento", status: "Aguardando profissional" },
  { id: "H-1002", priority: "Alta", patient: "Solicitação de procedimento", status: "Aguardando aprovação" }
];

export default function Home() {
  return <main className="shell">
    <header><div><p className="eyebrow">Clínica • Atendimento inteligente</p><h1>Fila de atendimento</h1></div><span className="role">Profissional/clinician</span></header>
    <section className="summary"><div><strong>2</strong><span>Transferências abertas</span></div><div><strong>1</strong><span>Prioridade emergência</span></div><div><strong>0</strong><span>Procedimentos sem aprovação</span></div></section>
    <section className="card"><div className="cardHeader"><h2>Transferências humanas</h2><button>Atualizar</button></div><div className="table">{queue.map(item => <article className="row" key={item.id}><div><strong>{item.id}</strong><span>{item.patient}</span></div><span className={item.priority === "Emergência" ? "danger badge" : "warning badge"}>{item.priority}</span><span>{item.status}</span><button className="primary">Assumir</button></article>)}</div></section>
  </main>;
}
