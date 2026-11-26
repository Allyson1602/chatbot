# Checklist de Qualidade dos Requisitos: Plataforma de Atendimento Inteligente da Clínica

**Objetivo**: Validar a completude, clareza, segurança e rastreabilidade dos requisitos.
**Criado em**: 2026-11-26
**Funcionalidade**: [spec.md](../spec.md)
**Responsabilidade pela revisão**: Este é um artefato de qualidade dos requisitos,
mantido pelo revisor. Itens não marcados exigem revisão e não indicam o status da implementação.

## Segurança e escopo clínico

- [x] CHK001 A fronteira entre assistência informativa, orientação clínica e decisão
  profissional está explícita para cada jornada do usuário?
- [x] CHK002 Todo fluxo de agendamento de procedimento exige aprovação profissional
  válida, incluindo tentativas repetidas, callbacks, reagendamentos e ações administrativas?
- [x] CHK003 Os fluxos de emergência, incerteza, intenção não suportada e solicitação
  de atendimento humano estão definidos com resultados seguros e sem efeito colateral de agendamento?

## Privacidade e autorização

- [x] CHK004 As regras de finalidade, base legal, revogação de consentimento, retenção,
  exportação, correção e exclusão/anonimização estão especificadas com responsabilidade definida?
- [x] CHK005 As permissões por função e os escopos dos recursos protegidos estão completos
  para a API e a interface administrativa?
- [x] CHK006 A especificação define os limites de mascaramento para logs, prompts,
  metadados de auditoria, exportações e telas administrativas?

## Integração e confiabilidade

- [x] CHK007 Os timeouts dos provedores, limites de taxa, respostas malformadas, conflitos
  e entregas duplicadas possuem resultados observáveis e recuperáveis?
- [x] CHK008 A responsabilidade pelo Outbox/Inbox, as chaves de idempotência, os limites
  de retentativa e o tratamento de dead letter estão suficientemente precisos para uma implementação consistente?
- [x] CHK009 As regras de versionamento e compatibilidade da API e dos eventos estão claras?

## Aceitação e mensuração

- [x] CHK010 Cada história de usuário P1 possui um teste independente com resultados observáveis?
- [x] CHK011 Os critérios de sucesso de desempenho, efeitos duplicados, auditoria e privacidade
  são mensuráveis e verificáveis em um ambiente definido?
- [x] CHK012 Todas as entidades principais, transições de estado e invariantes estão representadas
  no modelo de dados ou nos contratos?
