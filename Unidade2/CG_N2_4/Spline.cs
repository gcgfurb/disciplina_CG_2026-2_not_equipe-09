using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Spline : Objeto
  {
    private char rotuloAtual;
    private int ptoSelecionado = 0;
    private readonly int splineQtdPtoMax = 10;
    private int splineQtdPto = 10;
    private readonly Ponto[] pontos = new Ponto[4];
    private readonly SegReta[] poliedro = new SegReta[3];
    private readonly Shader shaderSelecionado = new("Shaders/shader.vert", "Shaders/shaderVermelha.frag");
    private readonly Shader shaderNormal = new("Shaders/shader.vert", "Shaders/shaderBranca.frag");

    public Spline(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      rotuloAtual = _rotulo;
      PrimitivaTipo = PrimitiveType.LineStrip;
      ShaderObjeto = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag");

      Ponto4D[] iniciais = [new(0.5, -0.5), new(0.5, 0.5), new(-0.5, 0.5), new(-0.5, -0.5)];
      for (int i = 0; i < 4; i++)
      {
        pontos[i] = new Ponto(this, ref rotuloAtual, iniciais[i]) { ShaderObjeto = shaderNormal };
      }
      pontos[0].ShaderObjeto = shaderSelecionado;

      Shader ciano = new("Shaders/shader.vert", "Shaders/shaderCiano.frag");
      for (int i = 0; i < 3; i++)
        poliedro[i] = new SegReta(this, ref rotuloAtual, iniciais[i], iniciais[i + 1]) { ShaderObjeto = ciano };
      Atualizar();
    }

    public void SplineQtdPto(int inc)
    {
      splineQtdPto = System.Math.Clamp(splineQtdPto + inc, 2, splineQtdPtoMax);
      Atualizar();
    }

    // move o ponto selecionado ou, se proximo, seleciona o próximo ponto de controle
    public void AtualizarSpline(Ponto4D ptoInc, bool proximo)
    {
      if (proximo)
      {
        pontos[ptoSelecionado].ShaderObjeto = shaderNormal;
        ptoSelecionado = (ptoSelecionado + 1) % 4;
        pontos[ptoSelecionado].ShaderObjeto = shaderSelecionado;
        return;
      }
      Ponto4D p = pontos[ptoSelecionado].PontosId(0);
      pontos[ptoSelecionado].PontosAlterar(new Ponto4D(p.X + ptoInc.X, p.Y + ptoInc.Y), 0);
      Atualizar();
    }

    // Bézier cúbica: B(t) = (1-t)³P0 + 3t(1-t)²P1 + 3t²(1-t)P2 + t³P3
    private void Atualizar()
    {
      List<Ponto4D> curva = [];
      for (int i = 0; i <= splineQtdPto; i++)
      {
        double t = (double)i / splineQtdPto, u = 1 - t;
        double[] peso = [u * u * u, 3 * t * u * u, 3 * t * t * u, t * t * t];
        double x = 0, y = 0;
        for (int k = 0; k < 4; k++)
        {
          x += peso[k] * pontos[k].PontosId(0).X;
          y += peso[k] * pontos[k].PontosId(0).Y;
        }
        curva.Add(new Ponto4D(x, y));
      }
      pontosLista = curva;
      base.ObjetoAtualizar();

      for (int k = 0; k < 3; k++)
      {
        poliedro[k].PontosAlterar(pontos[k].PontosId(0), 0);
        poliedro[k].PontosAlterar(pontos[k + 1].PontosId(0), 1);
      }
    }
  }
}
