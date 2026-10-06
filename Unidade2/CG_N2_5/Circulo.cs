using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Circulo : Objeto
  {
    private readonly double raio;

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio) : this(_paiRef, ref _rotulo, _raio, new Ponto4D())
    {
    }

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio, Ponto4D ptoDeslocamento) : base(_paiRef, ref _rotulo)
    {
      raio = _raio;
      PrimitivaTipo = PrimitiveType.LineLoop;
      Atualizar(ptoDeslocamento);
    }

    // 72 pontos no perímetro, com o centro em ptoDeslocamento
    public void Atualizar(Ponto4D ptoDeslocamento)
    {
      List<Ponto4D> lista = [];
      for (int ang = 0; ang < 360; ang += 5)
      {
        Ponto4D pto = Matematica.GerarPtosCirculo(ang, raio);
        lista.Add(new Ponto4D(pto.X + ptoDeslocamento.X, pto.Y + ptoDeslocamento.Y));
      }
      pontosLista = lista;
      base.ObjetoAtualizar();
    }
  }
}
