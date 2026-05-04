
public class SistemaManutencao
{
    private List<Equipamento> equipamentos = new List<Equipamento>();
    private int proximoId;

    public SistemaManutencao()
    {
        equipamentos = new List<Equipamento>();
        proximoId = 1;
    }

    public int GetProximoId()
    {
        return proximoId;
    }

    public void CadastrarEquipamento(Equipamento equipamento)
    {
        equipamentos.Add(equipamento);
        proximoId++;
        Console.WriteLine($"\n  Equipamento cadastrado com sucesso! ID: {equipamento.GetId()}");
    }

    public void ListarEquipamentos()
    {
        if (equipamentos.Count == 0)
        {
            Console.WriteLine("\n  Nenhum equipamento cadastrado.");
            return;
        }

        Console.WriteLine("\n╔══════════════════════════════════════╗");
        Console.WriteLine("  ║       LISTA DE EQUIPAMENTOS          ║");
        Console.WriteLine("  ╚══════════════════════════════════════╝\n");

        foreach (var e in equipamentos)
        {
            Console.WriteLine("  ----------------------------------------");
            e.ExibirInfo();
        }
        Console.WriteLine("  ----------------------------------------");
    }

    public Equipamento? BuscarPorId(int id)
    {
        foreach (var e in equipamentos)
        {
            if (e.GetId() == id)
                return e;
        }
        return null;
    }

    public void AlterarStatus(int id, string novoStatus)
    {
        var equipamento = BuscarPorId(id);
        if (equipamento != null)
        {
            equipamento.SetStatus(novoStatus);
            Console.WriteLine($"\n  Status atualizado para: {novoStatus}");
        }
        else
        {
            Console.WriteLine("\n  Equipamento não encontrado.");
        }
    }

    public void RemoverEquipamento(int id)
    {
        var equipamento = BuscarPorId(id);
        if (equipamento != null)
        {
            equipamentos.Remove(equipamento);
            Console.WriteLine("\n  Equipamento removido com sucesso!");
        }
        else
        {
            Console.WriteLine("\n  Equipamento não encontrado.");
        }
    }

    public void DiagnosticarTodos()
    {
        if (equipamentos.Count == 0)
        {
            Console.WriteLine("\n  Nenhum equipamento cadastrado.");
            return;
        }

        Console.WriteLine("\n ╔══════════════════════════════════════╗");
        Console.WriteLine( "  ║         DIAGNÓSTICO GERAL            ║");
        Console.WriteLine( "  ╚══════════════════════════════════════╝\n");

        foreach (var e in equipamentos)
        {
            e.Diagnosticar();
        }
    }

    public void GerarRelatorioGeral()
    {
        if (equipamentos.Count == 0)
        {
            Console.WriteLine("\n  Nenhum equipamento cadastrado.");
            return;
        }

        Console.WriteLine("\n ╔══════════════════════════════════════╗");
        Console.WriteLine( "  ║          RELATÓRIO GERAL             ║");
        Console.WriteLine( "  ╚══════════════════════════════════════╝\n");

        foreach (var e in equipamentos)
        {
            Console.WriteLine("  " + e.GerarRelatorio());
        }
    }
}