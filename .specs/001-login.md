# Funcionalidade: Login

## Objetivo

Permitir que um usuário autenticado acesse o sistema.

## Requisitos Funcionais

- O usuário informa email e senha.
- O email é obrigatório.
- O email deve possuir formato válido.
- A senha é obrigatória.
- A senha deve possuir no mínimo 8 caracteres.
- A senha deve ser armazenada utilizando algoritmo seguro de hash.
- Caso as credenciais estejam corretas, retornar um JWT.
- Caso estejam incorretas, retornar erro de autenticação.

## Regras de Negócio

- Conta bloqueada por 30 minutos após 5 tentativas.
- Não informar se o erro foi no email ou na senha.


## Casos de Uso

- Login válido.
- Senha incorreta.
- Usuário inexistente.
- Conta bloqueada.

## Critérios de Aceitação

- Deve retornar HTTP 200 em caso de sucesso.
{
    "accessToken": "...",
    "expiresIn": 3600
}
- Deve retornar HTTP 401 para credenciais inválidas.
{
    "message": "Credenciais inválidas."
}
- Deve retornar HTTP 423 quando a conta estiver bloqueada.
{
    "message": "Conta bloqueada, tente novamente em 30 minutos."
}

### Token JWT

- Expiração de 1 hora.
- Deve conter:
  - UserId
  - Email
  - Role