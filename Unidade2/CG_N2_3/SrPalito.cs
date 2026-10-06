using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  internal class SrPalito : Objeto
  {
    private double angulo = 45;
    private double raio = 0.5;
    private double pe = 0;

    public SrPalito(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.Lines;
      PrimitivaTamanho = 1;
      base.PontosAdicionar(new Ponto4D());
      base.PontosAdicionar(new Ponto4D());
      Atualizar();
    }

    // pé no eixo X e cabeça a (raio, ângulo) a partir do pé
    private void Atualizar()
    {
      Ponto4D ptoPe = new(pe, 0);
      Ponto4D cabeca = Matematica.GerarPtosCirculo(angulo, raio);
      base.PontosAlterar(ptoPe, 0);
      base.PontosAlterar(new Ponto4D(pe + cabeca.X, cabeca.Y), 1);
    }

    public void AtualizarPe(double peInc) { pe += peInc; Atualizar(); }
    public void AtualizarRaio(double raioInc) { raio += raioInc; Atualizar(); }
    public void AtualizarAngulo(double anguloInc) { angulo += anguloInc; Atualizar(); }
  }
}
