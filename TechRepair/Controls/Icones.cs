using System.Drawing.Drawing2D;

namespace TechRepair.Controls;

/// <summary>Conjunto de icones vetoriais desenhados em GDI+ (sem ficheiros externos).</summary>
public enum IconeTipo
{
    Painel,
    Clientes,
    Equipamentos,
    Tecnicos,
    Reparacoes,
    Relatorios,
    Adicionar,
    Editar,
    Eliminar,
    Pesquisar,
    Exportar,
    Atualizar,
    Guardar,
    Fechar,
    Voltar,
    Detalhes,
    Info
}

/// <summary>Desenha os icones da aplicacao.</summary>
public static class Icones
{
    /// <summary>Desenha o icone centrado na area indicada.</summary>
    public static void Desenhar(Graphics g, IconeTipo tipo, RectangleF area, Color cor)
    {
        // Ajusta a área ao menor lado para manter o ícone centrado e proporcional.
        float s = Math.Min(area.Width, area.Height);
        if (s <= 0) return;

        float x = area.X + (area.Width - s) / 2f;
        float y = area.Y + (area.Height - s) / 2f;

        using Pen linha = new(cor, Math.Max(1.4f, s * 0.095f))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using SolidBrush pincel = new(cor);

        // Coordenadas normalizadas (0 a 1) dentro do quadrado do icone.
        float X(float ox) => x + ox * s;
        float Y(float oy) => y + oy * s;
        PointF Ponto(float ox, float oy) => new(X(ox), Y(oy));
        void Segmento(float ox1, float oy1, float ox2, float oy2)
            => g.DrawLine(linha, X(ox1), Y(oy1), X(ox2), Y(oy2));
        void Poligono(params PointF[] pontos) => g.FillPolygon(pincel, pontos);

        // Cada opção desenha a forma correspondente usando as coordenadas normalizadas.
        switch (tipo)
        {
            case IconeTipo.Painel:
                DesenharQuadrados(g, pincel, x, y, s);
                break;

            case IconeTipo.Clientes:
                g.FillEllipse(pincel, X(0.31f), Y(0.08f), s * 0.38f, s * 0.38f);
                g.DrawArc(linha, X(0.12f), Y(0.52f), s * 0.76f, s * 0.62f, 190, 160);
                break;

            case IconeTipo.Equipamentos:
                g.DrawRectangle(linha, X(0.04f), Y(0.12f), s * 0.92f, s * 0.6f);
                Segmento(0.5f, 0.72f, 0.5f, 0.86f);
                Segmento(0.25f, 0.88f, 0.75f, 0.88f);
                break;

            case IconeTipo.Tecnicos:
                g.DrawEllipse(linha, X(0.24f), Y(0.24f), s * 0.52f, s * 0.52f);
                g.FillRectangle(pincel, X(0.44f), Y(0.02f), s * 0.12f, s * 0.2f);
                g.FillRectangle(pincel, X(0.44f), Y(0.78f), s * 0.12f, s * 0.2f);
                g.FillRectangle(pincel, X(0.02f), Y(0.44f), s * 0.2f, s * 0.12f);
                g.FillRectangle(pincel, X(0.78f), Y(0.44f), s * 0.2f, s * 0.12f);
                break;

            case IconeTipo.Reparacoes:
                g.DrawRectangle(linha, X(0.14f), Y(0.14f), s * 0.72f, s * 0.78f);
                g.FillRectangle(pincel, X(0.34f), Y(0.02f), s * 0.32f, s * 0.18f);
                Segmento(0.28f, 0.42f, 0.72f, 0.42f);
                Segmento(0.28f, 0.58f, 0.72f, 0.58f);
                Segmento(0.28f, 0.74f, 0.58f, 0.74f);
                break;

            case IconeTipo.Relatorios:
                g.FillRectangle(pincel, X(0.08f), Y(0.58f), s * 0.2f, s * 0.36f);
                g.FillRectangle(pincel, X(0.4f), Y(0.26f), s * 0.2f, s * 0.68f);
                g.FillRectangle(pincel, X(0.72f), Y(0.44f), s * 0.2f, s * 0.5f);
                Segmento(0.04f, 0.96f, 0.96f, 0.96f);
                break;

            case IconeTipo.Adicionar:
                Segmento(0.5f, 0.15f, 0.5f, 0.85f);
                Segmento(0.15f, 0.5f, 0.85f, 0.5f);
                break;

            case IconeTipo.Editar:
                Poligono(Ponto(0.24f, 0.76f), Ponto(0.68f, 0.32f), Ponto(0.78f, 0.42f), Ponto(0.34f, 0.86f));
                Segmento(0.12f, 0.88f, 0.32f, 0.68f);
                break;

            case IconeTipo.Eliminar:
                Segmento(0.06f, 0.24f, 0.94f, 0.24f);
                g.DrawRectangle(linha, X(0.18f), Y(0.24f), s * 0.64f, s * 0.7f);
                Segmento(0.36f, 0.24f, 0.36f, 0.08f);
                Segmento(0.36f, 0.08f, 0.64f, 0.08f);
                Segmento(0.64f, 0.08f, 0.64f, 0.24f);
                Segmento(0.38f, 0.4f, 0.38f, 0.8f);
                Segmento(0.62f, 0.4f, 0.62f, 0.8f);
                break;

            case IconeTipo.Pesquisar:
                g.DrawEllipse(linha, X(0.08f), Y(0.08f), s * 0.62f, s * 0.62f);
                Segmento(0.62f, 0.62f, 0.92f, 0.92f);
                break;

            case IconeTipo.Exportar:
                Segmento(0.5f, 0.08f, 0.5f, 0.58f);
                Segmento(0.3f, 0.4f, 0.5f, 0.6f);
                Segmento(0.7f, 0.4f, 0.5f, 0.6f);
                Segmento(0.12f, 0.72f, 0.12f, 0.92f);
                Segmento(0.12f, 0.92f, 0.88f, 0.92f);
                Segmento(0.88f, 0.92f, 0.88f, 0.72f);
                break;

            case IconeTipo.Atualizar:
                g.DrawArc(linha, X(0.12f), Y(0.12f), s * 0.76f, s * 0.76f, 40, 280);
                Poligono(Ponto(0.58f, 0.02f), Ponto(0.88f, 0.14f), Ponto(0.68f, 0.34f));
                break;

            case IconeTipo.Guardar:
                g.DrawRectangle(linha, X(0.08f), Y(0.08f), s * 0.84f, s * 0.84f);
                g.FillRectangle(pincel, X(0.3f), Y(0.08f), s * 0.4f, s * 0.28f);
                g.DrawRectangle(linha, X(0.24f), Y(0.52f), s * 0.52f, s * 0.4f);
                break;

            case IconeTipo.Fechar:
                Segmento(0.2f, 0.2f, 0.8f, 0.8f);
                Segmento(0.8f, 0.2f, 0.2f, 0.8f);
                break;

            case IconeTipo.Voltar:
                Segmento(0.58f, 0.12f, 0.58f, 0.88f);
                Poligono(Ponto(0.34f, 0.5f), Ponto(0.56f, 0.28f), Ponto(0.56f, 0.72f));
                break;

            case IconeTipo.Detalhes:
                g.DrawEllipse(linha, X(0.02f), Y(0.28f), s * 0.96f, s * 0.44f);
                g.FillEllipse(pincel, X(0.37f), Y(0.37f), s * 0.26f, s * 0.26f);
                break;

            case IconeTipo.Info:
                g.DrawEllipse(linha, X(0.06f), Y(0.06f), s * 0.88f, s * 0.88f);
                g.FillEllipse(pincel, X(0.45f), Y(0.24f), s * 0.1f, s * 0.1f);
                Segmento(0.5f, 0.44f, 0.5f, 0.76f);
                break;
        }
    }

    private static void DesenharQuadrados(Graphics g, SolidBrush pincel, float x, float y, float s)
    {
        // Divide o símbolo do painel em quatro blocos com espaçamento uniforme.
        float metade = s * 0.44f;
        float intervalo = s * 0.12f;
        g.FillRectangle(pincel, x, y, metade, metade);
        g.FillRectangle(pincel, x + metade + intervalo, y, metade, metade);
        g.FillRectangle(pincel, x, y + metade + intervalo, metade, metade);
        g.FillRectangle(pincel, x + metade + intervalo, y + metade + intervalo, metade, metade);
    }
}
