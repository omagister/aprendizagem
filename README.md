# aprendizagem
Aprendizagem de programação (C#)


## Git Básico

### O que é Git?
Git é um sistema de controle de versão distribuído que permite rastrear mudanças no código.

### Instalação
```bash
# Linux/macOS
sudo apt-get install git  # ou brew install git

# Windows
# Baixe em https://git-scm.com
```

### Configuração Inicial
```bash
git config --global user.name "Seu Nome"
git config --global user.email "seu.email@example.com"
```

### Comandos Essenciais

**Iniciar um repositório:**
```bash
git init
```

**Clonar um repositório:**
```bash
git clone <url>
```

**Verificar status:**
```bash
git status
```

**Adicionar arquivos:**
```bash
git add .           # Todos os arquivos
git add arquivo.cs  # Arquivo específico
```

**Fazer commit:**
```bash
git commit -m "Mensagem descritiva"
```

**Enviar para remoto:**
```bash
git push origin main
```

**Atualizar código local:**
```bash
git pull origin main
```

**Ver histórico:**
```bash
git log
```

### Fluxo Básico
1. Faça alterações no código
2. `git add .`
3. `git commit -m "descrição"`
4. `git push origin main`




## .NET CLI Básico

### O que é .NET CLI?
.NET CLI (Command Line Interface) é uma ferramenta para desenvolver, compilar e executar aplicações .NET a partir do terminal.

### Instalação
```bash
# Linux/macOS
# Baixe em https://dotnet.microsoft.com/download

# Windows
# Baixe o instalador em https://dotnet.microsoft.com/download
```

### Verificar Instalação
```bash
dotnet --version
```

### Comandos Essenciais

**Criar um novo projeto:**
```bash
dotnet new console -n MeuProjeto
dotnet new classlib -n MinhaLib
```

**Restaurar dependências:**
```bash
dotnet restore
```

**Compilar projeto:**
```bash
dotnet build
```

**Executar projeto:**
```bash
dotnet run
```

**Publicar projeto:**
```bash
dotnet publish -c Release
```

**Adicionar pacote NuGet:**
```bash
dotnet add package NomePacote
dotnet add package NomePacote --version 1.0.0
```

**Listar projetos:**
```bash
dotnet sln list
```

### Fluxo Básico
1. `dotnet new console -n MeuApp`
2. `cd MeuApp`
3. Edite o arquivo `Program.cs`
4. `dotnet build`
5. `dotnet run`

