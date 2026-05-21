public class Estado()
{
    public Cidade Cidade {get;set;}
    public Cidade GetCidade()
    {
        var cidade = this.Cidade;
        return cidade;
    }
}

// o estado pega a cidade