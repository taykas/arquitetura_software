using System.Net.Http.Headers;

public class Uno : ICarro
{

    private PneuDeEstrada pneu = new();

    // aqui eu fiquei confusa com a aplicação...
    private Placa placa {get;set;}

    public Cidade CidadeDeOrigem()
    {
        var cidade = placa.GetCidadeEstado();
        return cidade;
    }

    public void Acelerar() 
    => Console.WriteLine("Acelerando..");
    public void AlterarJanela()
    => Console.WriteLine("Abrindo/Fechando janela");
    public void AlterarPorta()
    => Console.WriteLine("Abrindo/Fechando Porta");
    public void AlterarPortaMalas()
    => Console.WriteLine("Abrindo/Fechando PortaMalas");
    public void Buzinar()
    => Console.WriteLine("Bip Bip!!");
    public void Desligar()
    => Console.WriteLine("Zzz...");
    public void Estacionar()
    => Console.WriteLine("Estacionando.");
    public void Frear()
    => Console.WriteLine("Freando");
    public void Ligar()
    => Console.WriteLine("VROOOMM VROOOOMM");
    public void VerificarGasolina()
    => Console.WriteLine("Tanque na metade");
    public void Viajar(string local)
    => Console.WriteLine($"Viajando até {local}");

    // eu nao sei implementar direto mas é mais ou menos assim:
    // 

    public void AtivarNitro()
    => throw new NotImplementedException("");
    public void AlterarArCondicionado()
    => throw new NotImplementedException("");
    public void AtivarPilotoAutomatico()
    => throw new NotImplementedException("");
    public void MedirPressaoDosPneus()
    => throw new NotImplementedException("");
    public void LigarArCondicionado()
    => throw new NotImplementedException("");
    public void DesligarArCondicionado()
    => throw new NotImplementedException("");
    public void AlterarModoArCondicionado(string modo)
    => throw new NotImplementedException("");

    public void LigarRadio()
    => Console.WriteLine("Radio ligado");
    public void DesligarRadio()
    => Console.WriteLine("Radio desligado");
    public void AlterarEstacaoRadio(string estacao)
    => Console.WriteLine("Estacao alt... 98 FM");
    public void AumentarVolumeRadio()
        => Console.WriteLine("Volume +1");
    public void DiminuirVolumeRadio()
        => Console.WriteLine("Volume -1");

    string ICarro.CidadeDeOrigem()
    {
        throw new NotImplementedException();
    }
}