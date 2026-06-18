using PlataformaCursos.Cursos;
using PlataformaCursos.Models;
using PlataformaCursos.Pagamentos;
using PlataformaCursos.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var plataforma = new PlataformaService();
PopularDados(plataforma);

ExibirCabecalho();

while (true)
{
    ExibirMenu();
    var opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            ListarCursos(plataforma);
            break;
        case "2":
            ListarAlunos(plataforma);
            break;
        case "3":
            MatricularAluno(plataforma);
            break;
        case "4":
            RegistrarProgresso(plataforma);
            break;
        case "5":
            ConsultarProgresso(plataforma);
            break;
        case "0":
            Console.WriteLine("\nEncerrando a plataforma. Até logo!");
            return;
        default:
            Console.WriteLine("\nOpção inválida. Tente novamente.");
            break;
    }

    Console.WriteLine("\nPressione qualquer tecla para continuar...");
    Console.ReadKey(true);
}

static void ExibirCabecalho()
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════════════════╗");
    Console.WriteLine("║       PLATAFORMA DE CURSOS - CENÁRIO 01          ║");
    Console.WriteLine("║         Programação Orientada a Objetos          ║");
    Console.WriteLine("╚══════════════════════════════════════════════════╝\n");
}

static void ExibirMenu()
{
    Console.WriteLine("\n────────── MENU ──────────");
    Console.WriteLine(" 1 - Listar cursos");
    Console.WriteLine(" 2 - Listar alunos");
    Console.WriteLine(" 3 - Matricular aluno em curso");
    Console.WriteLine(" 4 - Registrar progresso (concluir aula)");
    Console.WriteLine(" 5 - Consultar progresso do aluno");
    Console.WriteLine(" 0 - Sair");
    Console.Write("\nEscolha uma opção: ");
}

static void PopularDados(PlataformaService plataforma)
{
    var introProgramacao = new CursoGratuito(1, "Introdução à Programação",
        "Fundamentos de lógica e algoritmos");
    introProgramacao.AdicionarAula(new Aula(1, "O que é programação?", 15));
    introProgramacao.AdicionarAula(new Aula(2, "Variáveis e tipos de dados", 20));
    introProgramacao.AdicionarAula(new Aula(3, "Estruturas de controle", 25));

    var csharpAvancado = new CursoPago(2, "C# Avançado",
        "POO, LINQ, async/await e padrões de projeto", 199.90m);
    csharpAvancado.AdicionarAula(new Aula(4, "Herança e polimorfismo", 30));
    csharpAvancado.AdicionarAula(new Aula(5, "Interfaces e abstração", 30));
    csharpAvancado.AdicionarAula(new Aula(6, "Padrões de projeto", 40));

    var webDev = new CursoPago(3, "Desenvolvimento Web com ASP.NET",
        "APIs REST, Entity Framework e deploy", 249.90m);
    webDev.AdicionarAula(new Aula(7, "Fundamentos do ASP.NET Core", 35));
    webDev.AdicionarAula(new Aula(8, "Entity Framework Core", 40));
    webDev.AdicionarAula(new Aula(9, "Autenticação e autorização", 30));
    webDev.AdicionarAula(new Aula(10, "Deploy em produção", 25));

    plataforma.CadastrarCurso(introProgramacao);
    plataforma.CadastrarCurso(csharpAvancado);
    plataforma.CadastrarCurso(webDev);

    plataforma.CadastrarAluno(new Aluno(1, "Ana Silva", "ana@email.com"));
    plataforma.CadastrarAluno(new Aluno(2, "Bruno Costa", "bruno@email.com"));
    plataforma.CadastrarAluno(new Aluno(3, "Carla Mendes", "carla@email.com"));
}

static void ListarCursos(PlataformaService plataforma)
{
    Console.WriteLine("\n── Cursos disponíveis ──\n");
    foreach (var curso in plataforma.Cursos)
    {
        Console.WriteLine($"  ID {curso.Id} | {curso}");
        Console.WriteLine($"         {curso.Descricao}");
        Console.WriteLine($"         Preço: {(curso.RequerPagamento() ? $"R$ {curso.ObterPreco():F2}" : "Grátis")}");
        foreach (var aula in curso.Aulas)
            Console.WriteLine($"           • {aula}");
        Console.WriteLine();
    }
}

static void ListarAlunos(PlataformaService plataforma)
{
    Console.WriteLine("\n── Alunos cadastrados ──\n");
    foreach (var aluno in plataforma.Alunos)
        Console.WriteLine($"  ID {aluno.Id} | {aluno}");
}

static void MatricularAluno(PlataformaService plataforma)
{
    Console.WriteLine("\n── Matrícula ──\n");
    var aluno = SelecionarAluno(plataforma);
    if (aluno is null) return;

    var curso = SelecionarCurso(plataforma);
    if (curso is null) return;

    try
    {
        IPagamento? pagamento = null;

        if (curso.RequerPagamento())
        {
            Console.WriteLine($"\nCurso pago: R$ {curso.ObterPreco():F2}");
            Console.WriteLine("Escolha o método de pagamento:");
            Console.WriteLine("  1 - Cartão");
            Console.WriteLine("  2 - Pix");
            Console.Write("Opção: ");
            var metodo = Console.ReadLine();

            pagamento = metodo switch
            {
                "1" => new PagamentoCartao("4532123456789012"),
                "2" => new PagamentoPix("aluno@email.com"),
                _ => throw new InvalidOperationException("Método de pagamento inválido.")
            };
        }

        var matricula = plataforma.Matricular(aluno, curso, pagamento);
        Console.WriteLine($"\nMatrícula #{matricula.Id} realizada com sucesso!");
        Console.WriteLine($"  Aluno: {aluno.Nome}");
        Console.WriteLine($"  Curso: {curso.Nome} [{curso.Tipo}]");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nErro: {ex.Message}");
    }
}

static void RegistrarProgresso(PlataformaService plataforma)
{
    Console.WriteLine("\n── Registrar progresso ──\n");
    var aluno = SelecionarAluno(plataforma);
    if (aluno is null) return;

    var matriculas = plataforma.ObterMatriculasDoAluno(aluno);
    if (matriculas.Count == 0)
    {
        Console.WriteLine("Aluno não possui matrículas.");
        return;
    }

    Console.WriteLine("Matrículas do aluno:");
    for (int i = 0; i < matriculas.Count; i++)
    {
        var m = matriculas[i];
        Console.WriteLine($"  {i + 1} - {m.Curso.Nome} ({m.CalcularProgresso():F0}% concluído)");
    }

    Console.Write("Escolha a matrícula: ");
    if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > matriculas.Count)
    {
        Console.WriteLine("Matrícula inválida.");
        return;
    }

    var matricula = matriculas[idx - 1];
    var aulasPendentes = matricula.Curso.Aulas
        .Where(a => !matricula.AulasConcluidas.Contains(a.Id))
        .ToList();

    if (aulasPendentes.Count == 0)
    {
        Console.WriteLine("Todas as aulas já foram concluídas!");
        return;
    }

    Console.WriteLine("\nAulas pendentes:");
    for (int i = 0; i < aulasPendentes.Count; i++)
        Console.WriteLine($"  {i + 1} - {aulasPendentes[i]}");

    Console.Write("Escolha a aula para concluir: ");
    if (!int.TryParse(Console.ReadLine(), out int aulaIdx) || aulaIdx < 1 || aulaIdx > aulasPendentes.Count)
    {
        Console.WriteLine("Aula inválida.");
        return;
    }

    try
    {
        plataforma.RegistrarProgresso(matricula, aulasPendentes[aulaIdx - 1].Id);
        Console.WriteLine($"\nAula concluída! Progresso: {matricula.CalcularProgresso():F0}%");

        if (matricula.EstaConcluida())
            Console.WriteLine("Parabéns! Curso concluído com sucesso!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}

static void ConsultarProgresso(PlataformaService plataforma)
{
    Console.WriteLine("\n── Progresso do aluno ──\n");
    var aluno = SelecionarAluno(plataforma);
    if (aluno is null) return;

    var matriculas = plataforma.ObterMatriculasDoAluno(aluno);
    if (matriculas.Count == 0)
    {
        Console.WriteLine("Aluno não possui matrículas.");
        return;
    }

    foreach (var m in matriculas)
    {
        Console.WriteLine($"  Curso: {m.Curso.Nome} [{m.Curso.Tipo}]");
        Console.WriteLine($"  Progresso: {m.CalcularProgresso():F0}% ({m.AulasConcluidas.Count}/{m.Curso.Aulas.Count} aulas)");
        Console.WriteLine($"  Status: {(m.EstaConcluida() ? "Concluído" : "Em andamento")}");
        Console.WriteLine("  Aulas:");
        foreach (var aula in m.Curso.Aulas)
        {
            var status = m.AulasConcluidas.Contains(aula.Id) ? "[✓]" : "[ ]";
            Console.WriteLine($"    {status} {aula.Titulo}");
        }
        Console.WriteLine();
    }
}

static Aluno? SelecionarAluno(PlataformaService plataforma)
{
    foreach (var a in plataforma.Alunos)
        Console.WriteLine($"  {a.Id} - {a.Nome}");
    Console.Write("ID do aluno: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) return null;
    return plataforma.Alunos.FirstOrDefault(a => a.Id == id);
}

static Curso? SelecionarCurso(PlataformaService plataforma)
{
    foreach (var c in plataforma.Cursos)
        Console.WriteLine($"  {c.Id} - {c.Nome} [{c.Tipo}]");
    Console.Write("ID do curso: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) return null;
    return plataforma.Cursos.FirstOrDefault(c => c.Id == id);
}
