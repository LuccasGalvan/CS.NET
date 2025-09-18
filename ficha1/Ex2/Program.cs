using Ex2;

//Funcionário somente comissão
var cristina = new Employee("Cristina", "Costa", 987_987_987, 0.06);
cristina.addVendaValue(10000);

//Funcionário base + comissão
var porfirio = new Employee("Porfirio", "Barros", 123_123_123, 0.06, 600);
porfirio.addVendaValue(5000);


//F2 representa o tipo de formatação do texto impresso
Console.WriteLine($"Funcionario: {cristina.Name} {cristina.Surname}");
Console.WriteLine($"NIF: {cristina.NIF}");
Console.WriteLine($"Vendas Totais: {cristina.Vendas.ToString("F2")}");
Console.WriteLine($"Comissao de Vendas: {cristina.Comissao.ToString("0.00")}");
Console.WriteLine($"Vencimento Final: {cristina.getSalarioTot().ToString("F2")}");

Console.WriteLine($"Funcionario: {porfirio.Name} {porfirio.Surname}");
Console.WriteLine($"NIF: {porfirio.NIF}");
Console.WriteLine($"Vendas Totais: {porfirio.Vendas.ToString("F2")}");
Console.WriteLine($"Comissao de Vendas: {porfirio.Comissao.ToString("0.00")}");
Console.WriteLine($"Vencimento Base: {porfirio.VencBase.ToString("F2")}");
Console.WriteLine($"Vencimento Final: {porfirio.getSalarioTot().ToString("F2")}");