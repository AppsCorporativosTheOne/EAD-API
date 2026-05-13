# Documentação da API EAD (THEONEEAD)

Esta referência descreve rotas, payloads e modelos para integração do frontend com o backend **THEONEEAD**.

## Configuração e identificação do aluno

| Configuração | Descrição |
|--------------|-----------|
| `ConnectionStrings:AcademicMySql` | MySQL do sistema acadêmico (mesmo banco; tabelas legadas + tabelas EAD novas). |
| `Mongo` | Progresso individual, fórum e entregas de tarefas. |
| `Ead:DevEstudanteId` | ID do estudante (`estudantes.id`) usado quando não há JWT (desenvolvimento). |
| Header `X-Estudante-Id` | Opcional em desenvolvimento se não houver token (sobrescreve após claims). |

**Autenticação JWT:** usa `JwtSettings` (assinatura simétrica, issuer/audience, tempos em minutos), e-mail SMTP (`Email`), código numérico de confirmação e tokens JWT para primeiro acesso e recuperação de senha. Credenciais em **`usuarios_ead`**. O vínculo com o acadêmico usa **CPF** na tabela **`estudantes`** nos fluxos de primeiro acesso e esqueci senha; no login, prioriza `estudante_id` em `usuarios_ead` (quando existir) ou coincide o login com `estudantes.email`.

**Configuração:** defina `JwtSettings` e `Email` nos `appsettings` por ambiente. Em produção, prefira secrets ou variáveis de ambiente em vez de credenciais no repositório.

**MySQL:** execute `THEONEEAD.Infrastructure/Scripts/alter_usuarios_ead_extrafields.sql` para criar `estudante_id` e `ultimo_acesso` (recomendado).

---

## Rotas de autenticação (anônimas)

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/auth/login` | `login`, `senha` → JWT com claim `estudante_id`. |
| POST | `/auth/esqueci-senha` | `login`, `cpf` (deve coincidir com `estudantes`) → envia e-mail + retorna token de recuperação. |
| POST | `/auth/primeiro-acesso` | `email`, `senha`, `senhaConfirmacao`, `cpf` → cria/atualiza usuário inativo e envia código. |
| POST | `/auth/validar-codigo` | `codigoAcesso`, `tokenAcesso` (JWT guardado em `primeiro_acesso`) → ativa usuário. |
| POST | `/auth/trocar-senha` | `recuperaSenhaToken`, `code`, `novaSenha` → redefine senha após recuperação. |

Demais rotas exigem **Authorization: Bearer {token}** (filtro global), exceto as acima com `[AllowAnonymous]`.

---

## Cursos (aluno)

### GET `/cursos`

Lista os cursos EAD em que o aluno está matriculado (`estudantes_cursos` + `cursos.tipo_curso = 2`) e para os quais existe registro em `curso_ead`.

**Resposta:** array de `CursoListagemDto`

```json
[
  {
    "cursoEadId": 1,
    "cursoAcademicoId": 10,
    "nome": "Nome do curso EAD",
    "percentual": 42.5
  }
]
```

### GET `/cursos/{id}`

`id` = **Curso EAD** (`curso_ead.id`).

**Resposta:** `CursoDetalheDto`

- `disciplinas[]`: inclui `bloqueada`, `percentual`, `conteudos[]`.
- Cada conteúdo inclui `bloqueado`, `concluido`, `dataConclusao`. URLs e texto podem ser omitidos quando `bloqueado === true`.
- `progresso`: espelho do documento MongoDB do aluno para o curso acadêmico.

---

## Conteúdo — concluir

### POST `/cursos/{cursoId}/conteudos/{conteudoId}/concluir`

- `cursoId` = **Curso EAD** (`curso_ead.id`).
- Marca o conteúdo como concluído no MongoDB se as **dependências** e **matrícula** forem válidas.

**Resposta:** `204 No Content`

**Erros:** `403` se bloqueado ou não matriculado; `404` se curso/conteúdo inexistente.

---

## Fórum

### GET `/forum/{tipo}/{id}`

- `tipo`: `disciplina` ou `conteudo` (path, case-insensitive).
- `id`: `disciplinas_ead.id` ou `conteudos_ead.id` conforme o tipo.

**Resposta:** array de `ForumThreadDto` (ver código: `ListarForumQuery.cs`).

### POST `/forum/{tipo}/{id}`

**Body:**

```json
{ "mensagem": "string" }
```

**Resposta:** `{ "id": "novoIdMongo" }`

---

## Tarefas

### POST `/tarefas/{conteudoId}/entregar`

Registra entrega no MongoDB. O conteúdo deve ser do **tipo** `tarefa`.

**Body (opcional):**

```json
{ "observacao": "string", "urlArquivo": "https://..." }
```

**Resposta:** `204 No Content`

### GET `/tarefas/pendentes`

Lista conteúdos do tipo **tarefa** ainda **não concluídos**, liberados pelas regras de dependência.

**Resposta:** array de `TarefaPendenteDto` (campos em camelCase via JSON padrão ASP.NET Core).

---

## Correção de tarefas (professor e administrador)

Requer JWT com perfil **`professor`** ou **`administrador`** (`ead_role` / claim de role).

Cada entrega no MongoDB possui `_id` (string hex), dados enviados pelo aluno e, após avaliação, `nota`, `comentarioCorrecao`, `avaliadoEm`, `avaliadoPor` e `pendenteCorrecao: false`.

### GET `/correcoes/tarefas/entregas`

Lista entregas registradas (`POST /tarefas/{conteudoId}/entregar`).

**Query (opcional):**

| Parâmetro | Descrição |
|-----------|-----------|
| `apenasPendentes` | `true` (padrão quando `todas` é `false`): só fila de correção. `false`: só já avaliadas. |
| `todas` | `true`: ignora filtro de situação (pendentes + avaliadas). |
| `cursoAcademicoId` | Filtra por curso acadêmico (`cursos.id`). |
| `conteudoId` | Filtra por conteúdo (`conteudos_ead.id`). |
| `estudanteId` | Filtra por aluno (`estudantes.id`). |
| `limite` | Máximo de linhas (1–500, padrão 100). |

**Resposta:** array de `TarefaEntregaCorrecaoItemDto` (inclui `nomeCurso`, `nomeDisciplina`, `tituloConteudo` quando o conteúdo existe no MySQL).

### GET `/correcoes/tarefas/entregas/{entregaId}`

Detalhe de uma entrega (`entregaId` = `_id` Mongo em string).

### POST `/correcoes/tarefas/entregas/{entregaId}/avaliar`

Registra nota e encerra pendência de correção.

**Body:**

```json
{
  "nota": 8.5,
  "comentarioCorrecao": "Ótimo raciocínio; revisar seção 2."
}
```

**`nota`:** decimal entre **0** e **10**. `comentarioCorrecao` opcional (máx. 4000 caracteres).

**Resposta:** `204 No Content`

---

## Admin (backoffice)

### POST `/admin/cursos`

```json
{
  "cursoAcademicoId": 10,
  "nome": "Nome exibido no EAD",
  "sequencial": false
}
```

**Resposta:** id numérico (`curso_ead.id`).

### POST `/admin/cursos/{cursoEadId}/disciplinas`

```json
{ "nome": "Disciplina", "ordem": 1 }
```

### POST `/admin/disciplinas/{disciplinaEadId}/conteudos`

```json
{
  "titulo": "Aula 1",
  "tipo": 1,
  "ordem": 1,
  "urlVideo": "https://...",
  "urlSlides": null,
  "conteudoTexto": null,
  "duracaoSegundos": 600
}
```

**`tipo`:** `1` vídeo, `2` slide, `3` texto, `4` tarefa.

### POST `/admin/cursos/{cursoEadId}/dependencias`

```json
{
  "tipo": 1,
  "origemId": 2,
  "destinoId": 3
}
```

**`tipo`:** `1` disciplina (`disciplinas_ead`), `2` conteúdo (`conteudos_ead`).

---

## Erros

Respostas JSON `application/problem+json` em falhas (middleware global).

---

## Script SQL

`THEONEEAD.Infrastructure/Scripts/ead_mysql_tables.sql`
