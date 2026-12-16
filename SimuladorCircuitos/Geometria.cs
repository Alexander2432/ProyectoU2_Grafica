using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimuladorCircuitos
{
    internal static class Rasterizador
    {
        public static void Linea(Point inicio, Point fin, Action<int, int> pixel)
        {
            int x = inicio.X;
            int y = inicio.Y;
            int dx = Math.Abs(fin.X - x);
            int dy = Math.Abs(fin.Y - y);
            int pasoX = x < fin.X ? 1 : -1;
            int pasoY = y < fin.Y ? 1 : -1;
            int error = dx - dy;

            while (true)
            {
                pixel(x, y);
                if (x == fin.X && y == fin.Y)
                    return;

                int dobleError = 2 * error;
                if (dobleError > -dy)
                {
                    error -= dy;
                    x += pasoX;
                }
                if (dobleError < dx)
                {
                    error += dx;
                    y += pasoY;
                }
            }
        }

        public static void Circulo(Point centro, int radio, Action<int, int> pixel)
        {
            int x = radio;
            int y = 0;
            int decision = 1 - radio;

            while (x >= y)
            {
                DibujarSimetricos(centro, x, y, pixel);
                DibujarSimetricos(centro, y, x, pixel);

                y++;
                if (decision < 0)
                {
                    decision += 2 * y + 1;
                }
                else
                {
                    x--;
                    decision += 2 * (y - x) + 1;
                }
            }
        }

        public static void Elipse(Point centro, int radioX, int radioY, Action<int, int> pixel)
        {
            if (radioX == 0 || radioY == 0)
            {
                Linea(new Point(centro.X - radioX, centro.Y - radioY),
                    new Point(centro.X + radioX, centro.Y + radioY), pixel);
                return;
            }

            double rx2 = (double)radioX * radioX;
            double ry2 = (double)radioY * radioY;
            int x = 0;
            int y = radioY;
            double dx = 0;
            double dy = 2 * rx2 * y;
            double decision = ry2 - rx2 * radioY + 0.25 * rx2;

            while (dx < dy)
            {
                DibujarSimetricos(centro, x, y, pixel);
                x++;
                dx += 2 * ry2;
                if (decision >= 0)
                {
                    y--;
                    dy -= 2 * rx2;
                    decision -= dy;
                }

                decision += dx + ry2;
            }

            decision = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1.0) * (y - 1.0) - rx2 * ry2;
            while (y > 0)
            {
                DibujarSimetricos(centro, x, y, pixel);
                y--;
                dy -= 2 * rx2;
                if (decision <= 0)
                {
                    x++;
                    dx += 2 * ry2;
                    decision += dx;
                }

                decision += rx2 - dy;
            }

            for (; x <= radioX; x++)
                DibujarSimetricos(centro, x, 0, pixel);
        }

        public static void RellenarPoligono(IList<Point> vertices, Action<int, int> pixel)
        {
            if (vertices.Count < 3)
                return;

            int minimoY = vertices[0].Y;
            int maximoY = minimoY;
            foreach (Point vertice in vertices)
            {
                minimoY = Math.Min(minimoY, vertice.Y);
                maximoY = Math.Max(maximoY, vertice.Y);
            }

            var cruces = new List<double>(vertices.Count);
            for (int y = minimoY; y < maximoY; y++)
            {
                cruces.Clear();
                double nivel = y + 0.5;
                for (int i = 0; i < vertices.Count; i++)
                {
                    Point a = vertices[i];
                    Point b = vertices[(i + 1) % vertices.Count];
                    if (nivel >= Math.Min(a.Y, b.Y) && nivel < Math.Max(a.Y, b.Y))
                        cruces.Add(a.X + (nivel - a.Y) * (b.X - a.X) / (b.Y - a.Y));
                }

                cruces.Sort();
                for (int i = 0; i + 1 < cruces.Count; i += 2)
                {
                    int izquierda = (int)Math.Ceiling(cruces[i] - 0.5);
                    int derecha = (int)Math.Ceiling(cruces[i + 1] - 0.5);
                    for (int x = izquierda; x < derecha; x++)
                        pixel(x, y);
                }
            }
        }

        private static void DibujarSimetricos(Point centro, int x, int y, Action<int, int> pixel)
        {
            pixel(centro.X + x, centro.Y + y);
            pixel(centro.X - x, centro.Y + y);
            pixel(centro.X + x, centro.Y - y);
            pixel(centro.X - x, centro.Y - y);
        }
    }

    internal static class Recorte
    {
        [Flags]
        private enum Borde
        {
            Ninguno = 0,
            Izquierdo = 1,
            Derecho = 2,
            Superior = 4,
            Inferior = 8
        }

        private static readonly Borde[] Bordes =
        {
            Borde.Izquierdo, Borde.Derecho, Borde.Superior, Borde.Inferior
        };

        public static bool Linea(Rectangle ventana, ref PointF inicio, ref PointF fin)
        {
            if (ventana.Width <= 0 || ventana.Height <= 0)
                return false;

            PointF a = inicio;
            PointF b = fin;
            Borde codigoA = Codigo(ventana, a);
            Borde codigoB = Codigo(ventana, b);

            while (true)
            {
                if ((codigoA | codigoB) == Borde.Ninguno)
                {
                    inicio = a;
                    fin = b;
                    return true;
                }
                if ((codigoA & codigoB) != Borde.Ninguno)
                    return false;

                Borde codigoExterior = codigoA != Borde.Ninguno ? codigoA : codigoB;
                foreach (Borde borde in Bordes)
                {
                    if ((codigoExterior & borde) == Borde.Ninguno)
                        continue;

                    PointF punto = Interseccion(ventana, borde, a, b);
                    if (codigoA != Borde.Ninguno)
                    {
                        a = punto;
                        codigoA = Codigo(ventana, a);
                    }
                    else
                    {
                        b = punto;
                        codigoB = Codigo(ventana, b);
                    }

                    break;
                }
            }
        }

        public static List<PointF> Poligono(Rectangle ventana, IList<PointF> vertices)
        {
            if (ventana.Width <= 0 || ventana.Height <= 0)
                return new List<PointF>();

            var salida = new List<PointF>(vertices);

            foreach (Borde borde in Bordes)
            {
                if (salida.Count == 0)
                    break;

                List<PointF> entrada = salida;
                salida = new List<PointF>();
                PointF anterior = entrada[entrada.Count - 1];
                bool anteriorDentro = (Codigo(ventana, anterior) & borde) == Borde.Ninguno;
                foreach (PointF actual in entrada)
                {
                    bool actualDentro = (Codigo(ventana, actual) & borde) == Borde.Ninguno;
                    if (anteriorDentro != actualDentro)
                        salida.Add(Interseccion(ventana, borde, anterior, actual));
                    if (actualDentro)
                        salida.Add(actual);

                    anterior = actual;
                    anteriorDentro = actualDentro;
                }
            }

            return salida;
        }

        private static Borde Codigo(Rectangle ventana, PointF punto)
        {
            Borde codigo = Borde.Ninguno;
            if (punto.X < ventana.Left)
                codigo |= Borde.Izquierdo;
            else if (punto.X > ventana.Right - 1)
                codigo |= Borde.Derecho;
            if (punto.Y < ventana.Top)
                codigo |= Borde.Superior;
            else if (punto.Y > ventana.Bottom - 1)
                codigo |= Borde.Inferior;

            return codigo;
        }

        private static PointF Interseccion(Rectangle ventana, Borde borde, PointF a, PointF b)
        {
            if (borde == Borde.Izquierdo || borde == Borde.Derecho)
            {
                int x = borde == Borde.Izquierdo ? ventana.Left : ventana.Right - 1;
                double t = (x - (double)a.X) / (b.X - (double)a.X);
                return new PointF(x, (float)(a.Y + t * (b.Y - (double)a.Y)));
            }

            int y = borde == Borde.Superior ? ventana.Top : ventana.Bottom - 1;
            double parametro = (y - (double)a.Y) / (b.Y - (double)a.Y);
            return new PointF((float)(a.X + parametro * (b.X - (double)a.X)), y);
        }
    }

    internal enum TipoTrayectoria
    {
        Recta,
        Bezier,
        BSpline
    }

    internal static class Curvas
    {
        public static List<PointF> Muestrear(IList<PointF> controles, TipoTrayectoria tipo)
        {
            if (controles.Count < 2 || tipo == TipoTrayectoria.Recta)
                return new List<PointF>(controles);

            double longitud = 0;
            for (int i = 1; i < controles.Count; i++)
            {
                double dx = controles[i].X - controles[i - 1].X;
                double dy = controles[i].Y - controles[i - 1].Y;
                longitud += Math.Sqrt(dx * dx + dy * dy);
            }

            int muestras = (int)Math.Max(24, Math.Min(1024, Math.Ceiling(longitud / 4)));
            int grado = Math.Min(3, controles.Count - 1);
            double[] nudos = tipo == TipoTrayectoria.BSpline ? CrearNudos(controles.Count, grado) : null;
            var auxiliares = new PointF[tipo == TipoTrayectoria.BSpline ? grado + 1 : controles.Count];
            var puntos = new List<PointF>(muestras + 1) { controles[0] };

            for (int i = 1; i < muestras; i++)
            {
                double t = (double)i / muestras;
                if (tipo == TipoTrayectoria.BSpline)
                    puntos.Add(DeBoor(controles, grado, nudos, auxiliares, t));
                else
                    puntos.Add(DeCasteljau(controles, auxiliares, t));
            }

            puntos.Add(controles[controles.Count - 1]);
            return puntos;
        }

        private static PointF DeCasteljau(IList<PointF> controles, PointF[] auxiliares, double t)
        {
            controles.CopyTo(auxiliares, 0);
            for (int cantidad = controles.Count - 1; cantidad > 0; cantidad--)
            {
                for (int i = 0; i < cantidad; i++)
                    auxiliares[i] = Interpolar(auxiliares[i], auxiliares[i + 1], t);
            }

            return auxiliares[0];
        }

        private static double[] CrearNudos(int cantidad, int grado)
        {
            var nudos = new double[cantidad + grado + 1];
            for (int i = grado + 1; i < cantidad; i++)
                nudos[i] = (double)(i - grado) / (cantidad - grado);
            for (int i = cantidad; i < nudos.Length; i++)
                nudos[i] = 1;

            return nudos;
        }

        private static PointF DeBoor(IList<PointF> controles, int grado, double[] nudos, PointF[] auxiliares, double t)
        {
            int tramo = grado;
            while (t >= nudos[tramo + 1])
                tramo++;

            for (int j = 0; j <= grado; j++)
                auxiliares[j] = controles[tramo - grado + j];

            for (int nivel = 1; nivel <= grado; nivel++)
            {
                for (int j = grado; j >= nivel; j--)
                {
                    int i = tramo - grado + j;
                    double peso = (t - nudos[i]) / (nudos[i + grado - nivel + 1] - nudos[i]);
                    auxiliares[j] = Interpolar(auxiliares[j - 1], auxiliares[j], peso);
                }
            }

            return auxiliares[grado];
        }

        private static PointF Interpolar(PointF a, PointF b, double t)
        {
            return new PointF((float)(a.X + t * (b.X - a.X)), (float)(a.Y + t * (b.Y - a.Y)));
        }
    }
}
