using System.Reflection.Metadata.Ecma335;

public class Placa()
{
    public Estado Estado {get;set;}
    public Cidade GetCidadeEstado()
    {
        var cidade_estado = Estado.GetCidade();
        return cidade_estado;
    }
}