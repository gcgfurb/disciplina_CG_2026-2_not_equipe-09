using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  internal class Circulo : Objeto
  {
    public Circulo(Objeto _paiRef, ref char _rotulo, double raio) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.Points;
      PrimitivaTamanho = 5;

      // 72 pontos no perímetro, de 5 em 5 graus
      for (int ang = 0; ang < 360; ang += 5)
        base.PontosAdicionar(Matematica.GerarPtosCirculo(ang, raio));
      base.ObjetoAtualizar();
    }
  }
}
