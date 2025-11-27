using static System.Console;

public class UX
{
	private readonly Banco _banco;
	private readonly string _titulo;

	public UX(string titulo, Banco banco)
	{
		_titulo = titulo;
		_banco = banco;
	}

	public void Executar()
	{
		CriarTitulo(_titulo);
		WriteLine(" [1] Criar Conta");
		WriteLine(" [2] Listar Contas");
		WriteLine(" [3] Efetuar Saque");
		WriteLine(" [4] Efetuar Depósito");
		WriteLine(" [5] Ajustar Limite (Aumentar/Diminuir)");
		ForegroundColor = ConsoleColor.Red;
		WriteLine("\n [9] Sair");
		ForegroundColor = ConsoleColor.White;
		CriarLinha();
		ForegroundColor = ConsoleColor.Yellow;
		Write(" Digite a opção desejada: ");
		var opcao = ReadLine() ?? "";
		ForegroundColor = ConsoleColor.White;

		switch (opcao)
		{
			case "1": CriarConta(); break;
			case "2": MenuListarContas(); break;
			case "3": MenuSacar(); break;
			case "4": MenuDepositar(); break;
			case "5": MenuAjustarLimite(); break;
		}

		if (opcao != "9")
		{
			Executar();
		}
		_banco.SaveContas();
	}

	private Conta? BuscarEAutenticarConta(string subTitulo)
	{
		CriarTitulo(_titulo + subTitulo);
		Write(" Número da Conta: ");
		var numeroStr = ReadLine();

		if (!int.TryParse(numeroStr, out var numero))
		{
			CriarRodape("ERRO: Número de conta inválido.");
			return null;
		}

		var conta = _banco.Contas.FirstOrDefault(c => c.Numero == numero);

		if (conta == null)
		{
			CriarRodape("ERRO: Conta não encontrada.");
			return null;
		}

		Write(" Senha: ");
		var senha = ReadLine();

		if (conta.Senha != senha)
		{
			CriarRodape("ERRO: Senha incorreta.");
			return null;
		}

		return conta;
	}

	private decimal LerValor(string prompt)
	{
		Write(prompt);
		var valorStr = ReadLine();
		if (decimal.TryParse(valorStr, out var valor) && valor > 0)
		{
			return valor;
		}
		return 0;
	}


	private void CriarConta()
	{
		CriarTitulo(_titulo + " - Criar Conta");
		Write(" Numero:  ");
		var numero = Convert.ToInt32(ReadLine());
		Write(" Cliente: ");
		var cliente = ReadLine() ?? "";
		Write(" CPF:     ");
		var cpf = ReadLine() ?? "";
		Write(" Senha:   ");
		var senha = ReadLine() ?? "";
		Write(" Limite:  ");
		var limite = Convert.ToDecimal(ReadLine());

		var conta = new Conta(numero, cliente, cpf, senha, limite);
		_banco.Contas.Add(conta);

		CriarRodape("Conta criada com sucesso!");
	}

	private void MenuListarContas()
	{
		CriarTitulo(_titulo + " - Listar Contas");
		foreach (var conta in _banco.Contas)
		{
			WriteLine($" Conta: {conta.Numero} - {conta.Cliente}");
			WriteLine($" Saldo: {conta.Saldo:C} | Limite: {conta.Limite:C}");
			WriteLine($" Saldo Disponível: {conta.SaldoDisponível:C}\n");
		}
		CriarRodape();
	}

	private void CriarLinha()
	{
		WriteLine("-------------------------------------------------");
	}

	private void CriarTitulo(string titulo)
	{
		Clear();
		ForegroundColor = ConsoleColor.White;
		CriarLinha();
		ForegroundColor = ConsoleColor.Yellow;
		WriteLine(" " + titulo);
		ForegroundColor = ConsoleColor.White;
		CriarLinha();
	}

	private void MenuSacar()
	{
		var conta = BuscarEAutenticarConta(" - Efetuar Saque");
		if (conta == null) return;

		WriteLine($" Saldo Disponível: {conta.SaldoDisponível:C}");
		var valor = LerValor(" Valor do Saque: ");

		if (valor <= 0)
		{
			CriarRodape("ERRO: O valor do saque deve ser positivo.");
			return;
		}

		if (conta.Sacar(valor))
		{
			CriarRodape($"Saque de {valor:C} realizado com sucesso! Novo Saldo: {conta.Saldo:C}");
		}
		else
		{
			CriarRodape("ERRO: Saldo insuficiente (considerando o limite).");
		}
	}

	private void MenuDepositar()
	{
		var conta = BuscarEAutenticarConta(" - Efetuar Depósito");
		if (conta == null) return;

		var valor = LerValor(" Valor do Depósito: ");

		if (valor <= 0)
		{
			CriarRodape("ERRO: O valor do depósito deve ser positivo.");
			return;
		}

		if (conta.Depositar(valor))
		{
			CriarRodape($"Depósito de {valor:C} realizado com sucesso! Novo Saldo: {conta.Saldo:C}");
		}
		else
		{
			CriarRodape("ERRO: Falha ao realizar depósito.");
		}
	}

	private void MenuAjustarLimite()
	{
		var conta = BuscarEAutenticarConta(" - Ajustar Limite");
		if (conta == null) return;

		CriarLinha();
		WriteLine($" Limite Atual: {conta.Limite:C}");
		CriarLinha();
		WriteLine(" [1] Aumentar Limite");
		WriteLine(" [2] Diminuir Limite");
		WriteLine(" [0] Voltar");
		CriarLinha();
		Write(" Digite a opção: ");
		var opcao = ReadLine();

		switch (opcao)
		{
			case "1":
				AumentarLimite(conta);
				break;
			case "2":
				DiminuirLimite(conta);
				break;
			case "0":
				break;
			default:
				CriarRodape("Opção inválida.");
				break;
		}
	}

	private void AumentarLimite(Conta conta)
	{
		var valor = LerValor($" Valor para Aumentar Limite (Limite Atual: {conta.Limite:C}): ");

		if (valor <= 0)
		{
			CriarRodape("ERRO: O valor do aumento deve ser positivo.");
			return;
		}

		if (conta.AumentarLimite(valor))
		{
			CriarRodape($"Limite aumentado em {valor:C}. Novo Limite: {conta.Limite:C}");
		}
		else
		{
			CriarRodape("ERRO: Falha ao aumentar limite.");
		}
	}

	private void DiminuirLimite(Conta conta)
	{
		var valor = LerValor($" Valor para Diminuir Limite (Limite Atual: {conta.Limite:C}): ");

		if (valor <= 0)
		{
			CriarRodape("ERRO: O valor da redução deve ser positivo.");
			return;
		}

		if (conta.DiminuirLimite(valor))
		{
			CriarRodape($"Limite diminuído em {valor:C}. Novo Limite: {conta.Limite:C}");
		}
		else
		{
			CriarRodape("ERRO: O limite não pode se tornar negativo com esta redução.");
		}
	}

	private void CriarRodape(string? mensagem = null)
	{
		CriarLinha();
		ForegroundColor = ConsoleColor.Green;
		if (mensagem != null)
			WriteLine(" " + mensagem);
		Write(" ENTER para continuar");
		ForegroundColor = ConsoleColor.White;
		ReadLine();
	}
}