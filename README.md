# Gestão de Ordens de Serviço - WinForms

Sistema desktop desenvolvido em C# Windows Forms (.NET Framework 4.6) para gestão de Ordens de Serviço, com controle financeiro simplificado, auditoria, controle de concorrência, paginação, relatórios gerenciais e exportação para PDF.

O projeto foi estruturado com separação de responsabilidades, simulando uma aplicação corporativa que poderia evoluir para produção.

## 1. Tecnologias utilizadas

- C#
- Windows Forms
- .NET Framework 4.6
- PostgreSQL
- Npgsql
- Newtonsoft.Json
- ReportViewer
- RDLC Report Designer
- ADO.NET com NpgsqlConnection e NpgsqlCommand
- Parâmetros nomeados
- Transações manuais com BeginTransaction
- Sem uso de ORM

## 2. Estrutura do projeto

```text
GestaoOS.WinForms
|
|-- Entities
|   |-- Cliente.cs
|   |-- Servico.cs
|   |-- OrdemServico.cs
|   |-- OrdemServicoItem.cs
|   |-- HistoricoStatusOS.cs
|   |-- Auditoria.cs
|   |-- RelatorioOrdemServicoDto.cs
|
|-- Infra
|   |-- DbConnectionFactory.cs
|   |-- AppLogger.cs
|   |-- DatabaseExceptionHandler.cs
|
|-- Repositories
|   |-- ClienteRepository.cs
|   |-- ServicoRepository.cs
|   |-- OrdemServicoRepository.cs
|   |-- AuditoriaRepository.cs
|   |-- RelatorioRepository.cs
|
|-- Services
|   |-- ClienteService.cs
|   |-- ServicoService.cs
|   |-- OrdemServicoService.cs
|   |-- RelatorioService.cs
|
|-- Reports
|   |-- RelatorioOrdensServico.rdlc
|
|-- UI
|   |-- FrmPrincipal.cs
|   |-- FrmClientes.cs
|   |-- FrmClienteEditar.cs
|   |-- FrmServicos.cs
|   |-- FrmServicoEditar.cs
|   |-- FrmOrdensServico.cs
|   |-- FrmOrdemServicoEditar.cs
|   |-- FrmRelatorioOrdensServico.cs
|   |-- Styles
|       |-- AppStyle.cs
|
|-- Utils
|   |-- ValidationUtils.cs
|   |-- FileUtils.cs
|
|-- Exceptions
|   |-- RegraNegocioException.cs
```

## 3. Arquitetura adotada

O projeto segue uma arquitetura em camadas simples e objetiva:

```text
UI -> Services -> Repositories -> Banco de Dados
```

### UI

A camada de interface contém os formulários WinForms. Ela é responsável por:

- Receber entradas do usuário.
- Exibir mensagens amigáveis.
- Carregar combos e grids.
- Abrir telas de cadastro, edição, listagem e relatório.

A UI não concentra as regras de negócio principais.

### Services

A camada de serviços concentra as regras de negócio e validações, por exemplo:

- Validação de cliente.
- Validação de CPF/CNPJ.
- Validação de serviço.
- Regras de cálculo de Ordem de Serviço.
- Bloqueio de alteração de itens quando a OS está concluída ou cancelada.
- Validação para impedir conclusão de OS com valor total igual a zero.
- Controle transacional da OS.
- Controle de concorrência.

### Repositories

A camada de repositórios contém o acesso a dados com ADO.NET/Npgsql. Ela é responsável por:

- Executar comandos SQL.
- Usar NpgsqlConnection e NpgsqlCommand.
- Usar parâmetros nomeados.
- Fazer consultas paginadas com LIMIT/OFFSET.
- Inserir, atualizar e consultar registros.

Os repositórios não concentram regra de negócio.

### Infra

A camada de infraestrutura contém recursos técnicos reutilizáveis:

- Criação de conexão com o banco.
- Log técnico em arquivo.
- Tratamento de exceções de banco com mensagens amigáveis.

### Utils

A camada de utilitários contém funções reutilizáveis, como:

- Validação de e-mail.
- Validação de CPF/CNPJ.
- Remoção de caracteres inválidos para nome de arquivo.

## 4. Decisões técnicas

### Acesso a dados sem ORM

O projeto não utiliza ORM. O acesso ao banco foi feito com NpgsqlConnection, NpgsqlCommand e parâmetros nomeados. Essa decisão permite demonstrar controle direto sobre SQL, transações, performance básica e tratamento de erros.

### Paginação nas listagens

As telas de listagem usam paginação com LIMIT/OFFSET para evitar carregar todos os registros de uma vez:

- Clientes
- Serviços
- Ordens de Serviço

### Itens carregados somente ao abrir a OS

A grid principal de Ordens de Serviço não carrega os itens automaticamente. Ela mostra apenas o resumo da OS. Os itens são carregados apenas quando o usuário abre a OS para edição, atendendo ao requisito de performance básica.

### Valor do item gravado na OS

Ao adicionar um serviço na OS, o sistema grava no item:

- Valor unitário aplicado.
- Percentual de imposto aplicado.
- Valor total do item.

Assim, se o cadastro do serviço for alterado depois, as OS antigas não são modificadas.

### Validações centralizadas

As validações principais ficam na camada de Services, evitando duplicação e reduzindo acoplamento com a UI.

### Logs técnicos

Erros técnicos são registrados em arquivo por meio do AppLogger. A UI mostra mensagens amigáveis ao usuário, enquanto o log preserva detalhes para diagnóstico.

## 5. Funcionalidades implementadas

### Clientes

- Cadastro de clientes.
- Edição de clientes.
- Exclusão controlada.
- Pesquisa com filtros combináveis: nome, documento e ativo.
- Documento único no banco.
- Validação de CPF/CNPJ.
- Máscara dinâmica para CPF/CNPJ conforme tipo.
- Máscara de telefone.
- Validação de e-mail.
- Paginação.

### Serviços

- Cadastro de serviços.
- Edição de serviços.
- Exclusão controlada.
- Pesquisa por nome e ativo.
- Valor base maior que zero.
- Percentual de imposto entre 0 e 100.
- Paginação.

### Ordens de Serviço

- Cadastro de OS.
- Edição de OS.
- Inclusão de itens.
- Remoção de itens.
- Recalculo automático do valor total.
- Cálculo de imposto por item.
- Histórico de status.
- Auditoria.
- Controle de concorrência otimista.
- Bloqueio de itens em OS concluída ou cancelada.
- Bloqueio de conclusão com valor total igual a zero.

### Relatórios

- Relatório de Ordens de Serviço com ReportViewer/RDLC.
- Filtros por período, cliente e status.
- Dados agrupados por cliente.
- Total por cliente.
- Total geral.
- Total de impostos.
- Quantidade total de OS no período.
- Exportação para PDF.

## 6. Estratégia de concorrência

O sistema implementa controle de concorrência otimista por meio do campo versao na tabela ordens_servico.

Fluxo:

1. O usuário A abre uma OS.
2. O usuário B abre a mesma OS.
3. O usuário A salva alterações primeiro.
4. O sistema incrementa a versão da OS.
5. O usuário B tenta salvar com a versão antiga.
6. O sistema identifica que a versão não confere e impede a gravação.

Com isso, o sistema evita sobrescrever alterações feitas por outro usuário.

Exemplo conceitual do update:

```sql
UPDATE ordens_servico
SET observacao = @observacao,
    status = @status,
    valor_total = @valor_total,
    versao = versao + 1
WHERE id = @id
  AND versao = @versao;
```

Se nenhuma linha for atualizada, significa que ocorreu conflito de concorrência.

## 7. Estratégia transacional

A gravação da Ordem de Serviço ocorre em uma única transação. São persistidos juntos:

- Dados principais da OS.
- Itens da OS.
- Histórico de status.
- Auditoria.

Se qualquer etapa falhar, a transação é revertida com rollback.

Exemplo conceitual:

```csharp
using (var transaction = connection.BeginTransaction())
{
    try
    {
        // salvar OS
        // salvar itens
        // salvar histórico
        // salvar auditoria
        transaction.Commit();
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}
```

## 8. Regras de negócio principais

### Cliente

- Nome obrigatório.
- Documento obrigatório.
- Documento único.
- CPF válido para pessoa física.
- CNPJ válido para pessoa jurídica.
- E-mail válido quando preenchido.
- Não permitir exclusão se houver OS vinculada.

### Serviço

- Nome obrigatório.
- Valor base maior que zero.
- Percentual de imposto entre 0 e 100.
- Alteração de valor base não afeta OS já criadas.

### Ordem de Serviço

- Valor total calculado pelos itens.
- Total do item calculado por quantidade, valor unitário e imposto aplicado.
- Não permite concluir OS com valor total igual a zero.
- Não permite editar itens em OS concluída ou cancelada.
- Histórico e auditoria registrados em alterações relevantes.

## 9. Pacotes NuGet utilizados

Pacotes principais:

```text
Npgsql
Newtonsoft.Json
Microsoft.ReportingServices.ReportViewerControl.WinForms
```

Dependências auxiliares podem ser instaladas automaticamente, por exemplo:

```text
System.Buffers
System.Memory
System.Numerics.Vectors
System.Runtime.CompilerServices.Unsafe
System.Threading.Tasks.Extensions
System.ValueTuple
System.Text.Encodings.Web
```

Essas dependências são normais em projetos que usam Npgsql, Newtonsoft.Json e ReportViewer.

## 10. Extensão para RDLC

Para criar e editar o relatório .rdlc no Visual Studio, foi utilizada a extensão:

```text
Microsoft RDLC Report Designer 2022+
```

Instalação:

```text
Visual Studio -> Extensions -> Manage Extensions
```

Pesquisar por:

```text
Microsoft RDLC Report Designer 2022+
```

Clicar em Install, fechar o Visual Studio e concluir o instalador da extensão. Depois de reabrir o Visual Studio, a opção de relatório RDLC passa a aparecer em Add > New Item.

## 11. Observação sobre exportação PDF em Debug

Durante a exportação para PDF pelo ReportViewer, pode aparecer em modo Debug o alerta:

```text
Managed Debugging Assistant 'PInvokeStackImbalance'
```

Esse alerta vem de uma chamada interna do ReportViewer durante a renderização do PDF. A exportação do PDF funciona normalmente.

Para evitar que o Visual Studio interrompa a execução em modo Debug, foi desabilitado o alerta em:

```text
Debug -> Windows -> Exception Settings
```

Pesquisar por:

```text
PInvokeStackImbalance
```

Desmarcar em Managed Debugging Assistants.

Esse ajuste não altera o código da aplicação.

## 12. Como rodar o projeto

1. Criar o banco PostgreSQL.
2. Executar o script SQL completo entregue junto ao projeto.
3. Conferir a string de conexão no App.config.
4. Restaurar os pacotes NuGet.
5. Instalar a extensão RDLC se for editar o relatório.
6. Compilar a solução.
7. Executar o projeto WinForms.

## 13. String de conexão exemplo

No App.config:

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Host=localhost;Port=5432;Database=gestao_os;Username=postgres;Password=postgreP@ss"
       providerName="Npgsql" />
</connectionStrings>
```

Ajustar Database, Username e Password conforme o ambiente local.

## 14. Testes recomendados

### Clientes

- Cadastrar cliente pessoa física com CPF válido.
- Cadastrar cliente pessoa jurídica com CNPJ válido.
- Tentar cadastrar CPF/CNPJ inválido.
- Tentar cadastrar documento duplicado.
- Pesquisar por nome, documento e ativo.
- Editar cliente.
- Tentar excluir cliente com OS vinculada.

### Serviços

- Cadastrar serviço válido.
- Tentar cadastrar valor base igual a zero.
- Tentar cadastrar imposto menor que 0 ou maior que 100.
- Editar serviço.
- Confirmar que OS antigas preservam valores do item.
- Testar paginação.

### Ordens de Serviço

- Criar OS com cliente e item.
- Adicionar item.
- Remover item.
- Confirmar recalculo do valor total.
- Salvar OS.
- Abrir OS pela listagem ou duplo clique.
- Concluir OS com valor maior que zero.
- Tentar concluir OS sem valor.
- Confirmar bloqueio de itens em OS concluída ou cancelada.

### Concorrência

- Abrir a mesma OS em duas instâncias.
- Salvar na primeira.
- Tentar salvar na segunda.
- Confirmar mensagem de conflito de concorrência.

### Relatório

- Gerar relatório com Cliente Todos.
- Gerar relatório por cliente específico.
- Gerar relatório por status.
- Gerar relatório sem dados.
- Exportar para PDF.
- Conferir total por cliente, total geral, impostos e quantidade de OS.


