# 🔐 AuthApi – Autenticação JWT com ASP.NET Core

## 📌 Sobre o projeto
Este projeto é uma API de autenticação desenvolvida em **ASP.NET Core**, utilizando **JWT (JSON Web Token)** para controle de acesso seguro a endpoints protegidos.  
O objetivo foi aprender e implementar um fluxo completo de login e autorização.

---

## 🚀 Funcionalidades
- Login com usuário e senha.
- Geração de **JWT válido** com algoritmo **HS256**.
- Configuração de **Issuer**, **Audience** e chave secreta no `appsettings.json`.
- Endpoints protegidos com `[Authorize]`.
- Retorno de token para uso em requisições autenticadas.

---

## 🛠️ Tecnologias utilizadas
- **ASP.NET Core 8**
- **JWT (System.IdentityModel.Tokens.Jwt)**
- **Postman** para testes
- **C#** como linguagem principal

---

## ⚙️ Configuração
No arquivo `appsettings.json`, configure sua chave JWT (mínimo 256 bits):

```json
{
  "Jwt": {
    "Key": "sua-chave-super-secreta-com-mais-de-32-caracteres",
    "Issuer": "AuthApi",
    "Audience": "AuthApiUsers"
  }
}
