using Calculadora_IMC_WEB.Services;

namespace TesteIMC_MSTeste;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void CalcularIMC_PesoNormal()
    {
        var servico = new ImcCalculatorService();
        double peso = 80.0;
        double altura = 1.93;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(21.48, resultado.Imc, 0.01);
    }

    [TestMethod]
    public void ObterClassificacao_Sobrepeso()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 27.5;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.AreEqual("Sobrepeso", classificacao);
    }

    [TestMethod]
    public void ObterClassificacao_AbaixoDoPeso()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 17.0;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.AreEqual("Abaixo do peso", classificacao);
    }

    [TestMethod]
    public void ObterClassificacao_PesoNormal()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 22.0;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.AreEqual("Peso normal", classificacao);
    }

    [TestMethod]
    public void ObterClassificacao_ObesidadeGrauI()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 32.0;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.AreEqual("Obesidade Grau I", classificacao);
    }

    [TestMethod]
    public void ObterClassificacao_ObesidadeGrauII()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 37.0;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.AreEqual("Obesidade Grau II", classificacao);
    }

    [TestMethod]
    public void ObterClassificacao_ObesidadeGrauIII()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 42.0;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.AreEqual("Obesidade Grau III", classificacao);
    }

    [TestMethod]
    public void CalcularIMC_Obesidade()
    {
        var servico = new ImcCalculatorService();
        double peso = 120.0;
        double altura = 1.70;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(41.52, resultado.Imc, 0.01);
    }
}