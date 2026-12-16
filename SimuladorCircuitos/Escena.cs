using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace SimuladorCircuitos
{
    internal enum TipoPrimitiva
    {
        Linea,
        Circulo,
        Elipse,
        Poligono
    }

    internal sealed class Escena
    {
        private static readonly Color Fondo = Color.FromArgb(245, 247, 250);
        private static readonly Color Cuadricula = Color.FromArgb(198, 210, 222);
        private static readonly Color BordeFigura = Color.FromArgb(37, 79, 112);
        private static readonly Color RellenoFigura = Color.FromArgb(211, 231, 246);
        private static readonly Color Borrador = Color.FromArgb(84, 126, 163);
        private static readonly Color ControlesColor = Color.FromArgb(100, 119, 142);
        private static readonly Color Ruta = Color.FromArgb(13, 119, 112);
        private static readonly Color ColorRecorte = Color.FromArgb(160, 91, 28);
        private static readonly Color Carroceria = Color.FromArgb(217, 90, 42);
        private static readonly Color Ventana = Color.FromArgb(202, 232, 243);
        private static readonly Color Llanta = Color.FromArgb(32, 51, 73);
        private static readonly Color Cielo = Color.FromArgb(234, 243, 248);
        private static readonly Color Suelo = Color.FromArgb(230, 237, 241);
        private static readonly Color Asfalto = Color.FromArgb(63, 82, 101);
        private static readonly Color Marca = Color.FromArgb(243, 214, 136);

        private readonly List<Figura> figuras = new List<Figura>();
        private readonly List<PointF> controles = new List<PointF>();
        private readonly Lienzo mapaPlano = new Lienzo();
        private readonly Lienzo mapaPerspectiva = new Lienzo();
        private Recorrido recorrido = new Recorrido(new List<PointF>());
        private TipoTrayectoria tipoTrayectoria;
        private float distancia;

        internal TipoTrayectoria TipoTrayectoria
        {
            get { return tipoTrayectoria; }
            set
            {
                if (tipoTrayectoria == value)
                {
                    return;
                }

                tipoTrayectoria = value;
                RecalcularTrayectoria();
            }
        }

        internal Rectangle? VentanaRecorte { get; set; }
        internal IReadOnlyList<PointF> Controles { get { return controles; } }
        internal bool TieneTrayectoria { get { return recorrido.Longitud > 0; } }
        internal bool AlFinal { get { return TieneTrayectoria && distancia >= recorrido.Longitud; } }

        internal void AgregarFigura(TipoPrimitiva tipo, IReadOnlyList<Point> puntos)
        {
            var copia = new Point[puntos.Count];
            for (int i = 0; i < puntos.Count; i++)
            {
                copia[i] = puntos[i];
            }

            figuras.Add(new Figura(tipo, copia));
        }

        internal void AgregarControl(PointF punto)
        {
            controles.Add(punto);
            RecalcularTrayectoria();
        }

        internal void MoverControl(int indice, PointF punto)
        {
            controles[indice] = punto;
            RecalcularTrayectoria();
        }

        internal void LimpiarControles()
        {
            controles.Clear();
            RecalcularTrayectoria();
        }

        internal bool Avanzar(float paso)
        {
            distancia = Math.Min(distancia + Math.Max(0, paso), recorrido.Longitud);
            return TieneTrayectoria && !AlFinal;
        }

        internal void ReiniciarVehiculo()
        {
            distancia = 0;
        }

        internal void Dibujar(Bitmap mapa, TipoPrimitiva? tipoTemporal = null,
            IReadOnlyList<Point> puntosTemporales = null, Rectangle? recorteTemporal = null)
        {
            mapaPlano.Preparar(mapa.Size, Fondo, Fondo, mapa.Height);
            for (int y = 24; y < mapa.Height; y += 24)
            {
                for (int x = 24; x < mapa.Width; x += 24)
                {
                    mapaPlano.Pixel(x, y, Cuadricula);
                }
            }

            Rectangle? ventana = recorteTemporal ?? VentanaRecorte;
            foreach (Figura figura in figuras)
            {
                figura.Dibujar(mapaPlano, ventana, false);
            }

            if (tipoTemporal.HasValue && puntosTemporales != null)
            {
                new Figura(tipoTemporal.Value, puntosTemporales).Dibujar(mapaPlano, ventana, true);
            }

            if (ventana.HasValue && ventana.Value.Width > 0 && ventana.Value.Height > 0)
            {
                DibujarVentanaRecorte(ventana.Value);
            }

            for (int i = 1; i < controles.Count; i++)
            {
                mapaPlano.Linea(controles[i - 1], controles[i], ControlesColor, punteada: true);
            }

            for (int i = 1; i < recorrido.Puntos.Count; i++)
            {
                mapaPlano.Linea(recorrido.Puntos[i - 1], recorrido.Puntos[i], Ruta, gruesa: true);
            }

            foreach (PointF control in controles)
            {
                Point centro = Point.Round(control);
                mapaPlano.Poligono(new[]
                {
                    new PointF(centro.X - 4, centro.Y - 4), new PointF(centro.X + 4, centro.Y - 4),
                    new PointF(centro.X + 4, centro.Y + 4), new PointF(centro.X - 4, centro.Y + 4)
                }, Color.White, Ruta);
            }

            if (TieneTrayectoria)
            {
                PointF direccion;
                PointF posicion = recorrido.Posicion(distancia, out direccion);
                DibujarVehiculoPlano(posicion, direccion);
            }

            mapaPlano.CopiarA(mapa);
        }

        internal void DibujarPerspectiva(Bitmap mapa)
        {
            PointF posicion;
            PointF direccion;
            if (TieneTrayectoria)
            {
                posicion = recorrido.Posicion(distancia, out direccion);
            }
            else
            {
                posicion = new PointF(mapa.Width / 2f, mapa.Height / 2f);
                direccion = new PointF(0, -1);
            }

            var camara = new Camara(mapa.Size, posicion, direccion);
            mapaPerspectiva.Preparar(mapa.Size, Cielo, Suelo, camara.Horizonte);

            if (TieneTrayectoria)
            {
                float inicio = Math.Max(0, distancia - 45);
                float fin = Math.Min(recorrido.Longitud, distancia + 320);
                int tramos = Math.Max(1, (int)Math.Ceiling((fin - inicio) / 14));
                for (int i = tramos - 1; i >= 0; i--)
                {
                    float a = inicio + (fin - inicio) * i / tramos;
                    float b = inicio + (fin - inicio) * (i + 1) / tramos;
                    DibujarTramo(camara, a, b, i % 2 == 0);
                }
            }

            foreach (Figura figura in figuras)
            {
                figura.DibujarPerspectiva(mapaPerspectiva, camara);
            }

            if (TieneTrayectoria)
            {
                DibujarVehiculoPerspectiva(camara, posicion, direccion);
            }

            mapaPerspectiva.CopiarA(mapa);
        }

        private void RecalcularTrayectoria()
        {
            recorrido = new Recorrido(Curvas.Muestrear(controles, tipoTrayectoria));
            ReiniciarVehiculo();
        }

        private void DibujarVentanaRecorte(Rectangle ventana)
        {
            PointF superiorIzquierda = new PointF(ventana.Left, ventana.Top);
            PointF superiorDerecha = new PointF(ventana.Right - 1, ventana.Top);
            PointF inferiorDerecha = new PointF(ventana.Right - 1, ventana.Bottom - 1);
            PointF inferiorIzquierda = new PointF(ventana.Left, ventana.Bottom - 1);
            mapaPlano.Linea(superiorIzquierda, superiorDerecha, ColorRecorte, punteada: true);
            mapaPlano.Linea(superiorDerecha, inferiorDerecha, ColorRecorte, punteada: true);
            mapaPlano.Linea(inferiorDerecha, inferiorIzquierda, ColorRecorte, punteada: true);
            mapaPlano.Linea(inferiorIzquierda, superiorIzquierda, ColorRecorte, punteada: true);
        }

        private static PointF Transformar(PointF origen, PointF direccion, float avance, float lado)
        {
            return new PointF(origen.X + direccion.X * avance - direccion.Y * lado,
                origen.Y + direccion.Y * avance + direccion.X * lado);
        }

        private void DibujarVehiculoPlano(PointF posicion, PointF sentido)
        {
            var parte = new Func<float, float, PointF>((avance, lado) => Transformar(posicion, sentido, avance, lado));
            foreach (int avance in new[] { -9, 9 })
            {
                foreach (int lado in new[] { -8, 8 })
                {
                    mapaPlano.Poligono(new[]
                    {
                        parte(avance - 3, lado - 2), parte(avance + 3, lado - 2),
                        parte(avance + 3, lado + 2), parte(avance - 3, lado + 2)
                    }, Llanta, Llanta);
                }
            }

            mapaPlano.Poligono(new[]
            {
                parte(-15, -6), parte(9, -7), parte(15, -4), parte(15, 4),
                parte(9, 7), parte(-15, 6)
            }, Carroceria, Llanta);
            mapaPlano.Poligono(new[]
            {
                parte(-6, -4), parte(4, -5), parte(6, 5), parte(-6, 4)
            }, Ventana, Llanta);
        }

        private void DibujarTramo(Camara camara, float inicio, float fin, bool marcaCentral)
        {
            PointF sentidoInicial;
            PointF sentidoFinal;
            PointF desde = recorrido.Posicion(inicio, out sentidoInicial);
            PointF hasta = recorrido.Posicion(fin, out sentidoFinal);
            PointF izquierdaDesde = Transformar(desde, sentidoInicial, 0, -20);
            PointF izquierdaHasta = Transformar(hasta, sentidoFinal, 0, -20);
            PointF derechaDesde = Transformar(desde, sentidoInicial, 0, 20);
            PointF derechaHasta = Transformar(hasta, sentidoFinal, 0, 20);

            PointF a, b, c, d;
            if (camara.Proyectar(izquierdaDesde, 0, out a) && camara.Proyectar(izquierdaHasta, 0, out b)
                && camara.Proyectar(derechaHasta, 0, out c) && camara.Proyectar(derechaDesde, 0, out d))
            {
                mapaPerspectiva.Poligono(new[] { a, b, c, d }, Asfalto, Color.Empty);
                mapaPerspectiva.Linea(a, b, Color.White);
                mapaPerspectiva.Linea(c, d, Color.White);
            }

            if (marcaCentral && camara.Proyectar(desde, 0, out a) && camara.Proyectar(hasta, 0, out b))
            {
                mapaPerspectiva.Linea(a, b, Marca, gruesa: true);
            }
        }

        private void DibujarVehiculoPerspectiva(Camara camara, PointF posicion, PointF sentido)
        {
            foreach (int avance in new[] { -9, 9 })
            {
                foreach (int lado in new[] { -8, 8 })
                {
                    PointF rueda = Transformar(posicion, sentido, avance, lado);
                    DibujarCaja(camara, rueda, sentido, -3, 3, 2, 0, 5, Llanta);
                }
            }

            DibujarCaja(camara, posicion, sentido, -13, 14, 8, 2, 9, Carroceria);
            DibujarCaja(camara, posicion, sentido, -6, 5, 5, 9, 15, Ventana);
        }

        private void DibujarCaja(Camara camara, PointF posicion, PointF sentido,
            float atras, float delante, float ancho, float baseAltura, float techoAltura, Color color)
        {
            PointF[] planta =
            {
                Transformar(posicion, sentido, atras, -ancho), Transformar(posicion, sentido, delante, -ancho),
                Transformar(posicion, sentido, delante, ancho), Transformar(posicion, sentido, atras, ancho)
            };
            var inferior = new PointF[4];
            var superior = new PointF[4];
            for (int i = 0; i < planta.Length; i++)
            {
                if (!camara.Proyectar(planta[i], baseAltura, out inferior[i])
                    || !camara.Proyectar(planta[i], techoAltura, out superior[i]))
                {
                    return;
                }
            }

            var caras = new List<int> { 0, 1, 2, 3 };
            caras.Sort((a, b) => camara.DistanciaMedia(planta[b], planta[(b + 1) % 4])
                .CompareTo(camara.DistanciaMedia(planta[a], planta[(a + 1) % 4])));
            Color lateral = Color.FromArgb(color.R * 3 / 4, color.G * 3 / 4, color.B * 3 / 4);
            foreach (int i in caras)
            {
                int j = (i + 1) % 4;
                mapaPerspectiva.Poligono(new[] { inferior[i], inferior[j], superior[j], superior[i] }, lateral, Llanta);
            }

            mapaPerspectiva.Poligono(superior, color, Llanta);
        }

        private sealed class Figura
        {
            private readonly TipoPrimitiva tipo;
            private readonly IReadOnlyList<Point> puntos;

            internal Figura(TipoPrimitiva tipo, IReadOnlyList<Point> puntos)
            {
                this.tipo = tipo;
                this.puntos = puntos;
            }

            internal void Dibujar(Lienzo lienzo, Rectangle? ventana, bool temporal)
            {
                if (puntos.Count < 2)
                {
                    return;
                }

                Color borde = temporal ? Borrador : BordeFigura;
                Point a = puntos[0];
                Point b = puntos[1];
                switch (tipo)
                {
                    case TipoPrimitiva.Linea:
                        lienzo.Linea(a, b, borde, ventana);
                        break;
                    case TipoPrimitiva.Circulo:
                        double dx = b.X - a.X;
                        double dy = b.Y - a.Y;
                        int radio = (int)Math.Round(Math.Sqrt(dx * dx + dy * dy));
                        lienzo.Circulo(a, radio, borde);
                        break;
                    case TipoPrimitiva.Elipse:
                        var centro = new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2);
                        int radioX = Math.Abs(b.X - a.X) / 2;
                        int radioY = Math.Abs(b.Y - a.Y) / 2;
                        lienzo.Elipse(centro, radioX, radioY, borde);
                        break;
                    case TipoPrimitiva.Poligono:
                        if (temporal)
                        {
                            for (int i = 1; i < puntos.Count; i++)
                            {
                                lienzo.Linea(puntos[i - 1], puntos[i], borde, ventana);
                            }
                        }
                        else if (puntos.Count > 2)
                        {
                            var vertices = new PointF[puntos.Count];
                            for (int i = 0; i < puntos.Count; i++)
                            {
                                vertices[i] = puntos[i];
                            }

                            lienzo.Poligono(vertices, RellenoFigura, borde, ventana);
                        }
                        break;
                }
            }

            internal void DibujarPerspectiva(Lienzo lienzo, Camara camara)
            {
                if (puntos.Count < 2)
                    return;

                Point a = puntos[0];
                Point b = puntos[1];
                switch (tipo)
                {
                    case TipoPrimitiva.Linea:
                    {
                        PointF p1, p2;
                        if (camara.Proyectar(a, 0, out p1) && camara.Proyectar(b, 0, out p2))
                            lienzo.Linea(p1, p2, BordeFigura, gruesa: true);
                        break;
                    }
                    case TipoPrimitiva.Circulo:
                    {
                        double dx = b.X - a.X;
                        double dy = b.Y - a.Y;
                        float radio = (float)Math.Sqrt(dx * dx + dy * dy);
                        DibujarOvaloEnSuelo(lienzo, camara, a, radio, radio);
                        break;
                    }
                    case TipoPrimitiva.Elipse:
                    {
                        var centro = new PointF((a.X + b.X) / 2f, (a.Y + b.Y) / 2f);
                        float rx = Math.Abs(b.X - a.X) / 2f;
                        float ry = Math.Abs(b.Y - a.Y) / 2f;
                        DibujarOvaloEnSuelo(lienzo, camara, centro, rx, ry);
                        break;
                    }
                    case TipoPrimitiva.Poligono:
                        if (puntos.Count > 2)
                            DibujarPrisma(lienzo, camara, puntos, 22);
                        break;
                }
            }

            private static void DibujarOvaloEnSuelo(Lienzo lienzo, Camara camara, PointF centro, float rx, float ry)
            {
                if (rx < 1 || ry < 1)
                    return;

                const int segmentos = 16;
                var proyectados = new PointF[segmentos];
                for (int i = 0; i < segmentos; i++)
                {
                    double ang = 2.0 * Math.PI * i / segmentos;
                    var p = new PointF(centro.X + rx * (float)Math.Cos(ang), centro.Y + ry * (float)Math.Sin(ang));
                    if (!camara.Proyectar(p, 0, out proyectados[i]))
                        return;
                }

                lienzo.Poligono(proyectados, RellenoFigura, BordeFigura);
            }

            private static void DibujarPrisma(Lienzo lienzo, Camara camara, IReadOnlyList<Point> vertices, float altura)
            {
                var inferior = new PointF[vertices.Count];
                var superior = new PointF[vertices.Count];
                for (int i = 0; i < vertices.Count; i++)
                {
                    if (!camara.Proyectar(vertices[i], 0, out inferior[i])
                        || !camara.Proyectar(vertices[i], altura, out superior[i]))
                    {
                        return;
                    }
                }

                Color lateral = Color.FromArgb(165, 195, 220);
                for (int i = 0; i < vertices.Count; i++)
                {
                    int j = (i + 1) % vertices.Count;
                    lienzo.Poligono(new[] { inferior[i], inferior[j], superior[j], superior[i] }, lateral, BordeFigura);
                }

                lienzo.Poligono(superior, RellenoFigura, BordeFigura);
            }
        }

        private sealed class Recorrido
        {
            private readonly List<PointF> puntos = new List<PointF>();
            private readonly List<float> distancias = new List<float>();

            internal Recorrido(List<PointF> muestra)
            {
                float acumulada = 0;
                foreach (PointF punto in muestra)
                {
                    if (puntos.Count > 0)
                    {
                        PointF previo = puntos[puntos.Count - 1];
                        float longitud = LongitudVector(punto.X - previo.X, punto.Y - previo.Y);
                        if (longitud < 0.001f)
                        {
                            continue;
                        }

                        acumulada += longitud;
                    }

                    puntos.Add(punto);
                    distancias.Add(acumulada);
                }

                Longitud = acumulada;
            }

            internal IReadOnlyList<PointF> Puntos { get { return puntos; } }
            internal float Longitud { get; }

            internal PointF Posicion(float distancia, out PointF direccion)
            {
                int segmento = BuscarSegmento(distancia);
                float acumulada = distancias[segmento - 1];
                float longitud = distancias[segmento] - acumulada;
                PointF a = puntos[segmento - 1];
                PointF b = puntos[segmento];
                direccion = new PointF((b.X - a.X) / longitud, (b.Y - a.Y) / longitud);
                float avance = distancia - acumulada;
                return new PointF(a.X + direccion.X * avance, a.Y + direccion.Y * avance);
            }

            private int BuscarSegmento(float distancia)
            {
                int indice = distancias.BinarySearch(distancia);
                if (indice >= 0)
                {
                    return Math.Min(indice + 1, distancias.Count - 1);
                }

                return Math.Min(~indice, distancias.Count - 1);
            }

            private static float LongitudVector(float x, float y)
            {
                return (float)Math.Sqrt(x * x + y * y);
            }
        }

        private sealed class Camara
        {
            private const float Altura = 65;
            private const double Inclinacion = 0.26;
            private readonly float focal;
            private readonly float centroX;
            private readonly float centroY;
            private readonly PointF posicion;
            private readonly PointF direccion;
            private readonly float coseno = (float)Math.Cos(Inclinacion);
            private readonly float seno = (float)Math.Sin(Inclinacion);

            internal Camara(Size tamano, PointF objetivo, PointF direccion)
            {
                this.direccion = direccion;
                posicion = Transformar(objetivo, direccion, -125, 0);
                focal = Math.Min(tamano.Width, tamano.Height) * 0.9f;
                centroX = tamano.Width / 2f;
                centroY = tamano.Height / 2f;
            }

            internal int Horizonte { get { return (int)(centroY - focal * seno / coseno); } }

            internal bool Proyectar(PointF punto, float altura, out PointF pantalla)
            {
                float dx = punto.X - posicion.X;
                float dz = punto.Y - posicion.Y;
                float lateral = direccion.X * dz - direccion.Y * dx;
                float avance = direccion.X * dx + direccion.Y * dz;
                float vertical = altura - Altura;
                float profundidad = avance * coseno - vertical * seno;
                if (profundidad <= 8)
                {
                    pantalla = PointF.Empty;
                    return false;
                }

                float arriba = avance * seno + vertical * coseno;
                pantalla = new PointF(centroX + focal * lateral / profundidad,
                    centroY - focal * arriba / profundidad);
                return true;
            }

            internal float DistanciaMedia(PointF a, PointF b)
            {
                return direccion.X * ((a.X + b.X) / 2 - posicion.X)
                    + direccion.Y * ((a.Y + b.Y) / 2 - posicion.Y);
            }
        }

        private sealed class Lienzo
        {
            private Rectangle limites;
            private int[] pixeles = new int[0];

            internal void Preparar(Size tamano, Color arriba, Color abajo, int horizonte)
            {
                limites = new Rectangle(Point.Empty, tamano);
                int total = tamano.Width * tamano.Height;
                if (pixeles.Length != total)
                {
                    pixeles = new int[total];
                }

                int cambio = Math.Max(0, Math.Min(tamano.Height, horizonte)) * tamano.Width;
                int colorSuperior = arriba.ToArgb();
                int colorInferior = abajo.ToArgb();
                for (int i = 0; i < cambio; i++)
                {
                    pixeles[i] = colorSuperior;
                }

                for (int i = cambio; i < total; i++)
                {
                    pixeles[i] = colorInferior;
                }
            }

            internal void Pixel(int x, int y, Color color)
            {
                Pintar(x, y, color.ToArgb(), limites);
            }

            internal void Linea(PointF a, PointF b, Color color, Rectangle? ventana = null,
                bool punteada = false, bool gruesa = false)
            {
                Rectangle destino = Destino(ventana);
                if (!Recorte.Linea(destino, ref a, ref b))
                {
                    return;
                }

                int argb = color.ToArgb();
                int pasoTrazo = 0;
                Rasterizador.Linea(Point.Round(a), Point.Round(b), (x, y) =>
                {
                    if (!punteada || (pasoTrazo++ & 7) < 4)
                    {
                        Pintar(x, y, argb, destino);
                    }

                    if (gruesa)
                    {
                        Pintar(x - 1, y, argb, destino);
                        Pintar(x + 1, y, argb, destino);
                        Pintar(x, y - 1, argb, destino);
                        Pintar(x, y + 1, argb, destino);
                    }
                });
            }

            internal void Poligono(IList<PointF> puntos, Color relleno, Color borde, Rectangle? ventana = null)
            {
                Rectangle destino = Destino(ventana);
                List<PointF> recortados = Recorte.Poligono(destino, puntos);
                if (recortados.Count < 2)
                {
                    return;
                }

                var vertices = new Point[recortados.Count];
                for (int i = 0; i < recortados.Count; i++)
                {
                    vertices[i] = Point.Round(recortados[i]);
                }

                if (!relleno.IsEmpty && vertices.Length > 2)
                {
                    int argb = relleno.ToArgb();
                    Rasterizador.RellenarPoligono(vertices, (x, y) => Pintar(x, y, argb, destino));
                }

                if (!borde.IsEmpty)
                {
                    int argb = borde.ToArgb();
                    for (int i = 0; i < vertices.Length; i++)
                    {
                        Rasterizador.Linea(vertices[i], vertices[(i + 1) % vertices.Length],
                            (x, y) => Pintar(x, y, argb, destino));
                    }
                }
            }

            internal void Circulo(Point centro, int radio, Color color)
            {
                int argb = color.ToArgb();
                Rasterizador.Circulo(centro, radio, (x, y) => Pintar(x, y, argb, limites));
            }

            internal void Elipse(Point centro, int radioX, int radioY, Color color)
            {
                int argb = color.ToArgb();
                Rasterizador.Elipse(centro, radioX, radioY, (x, y) => Pintar(x, y, argb, limites));
            }

            internal void CopiarA(Bitmap mapa)
            {
                BitmapData datos = mapa.LockBits(limites, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                try
                {
                    if (datos.Stride == limites.Width * sizeof(int))
                    {
                        Marshal.Copy(pixeles, 0, datos.Scan0, pixeles.Length);
                    }
                    else
                    {
                        for (int y = 0; y < limites.Height; y++)
                        {
                            Marshal.Copy(pixeles, y * limites.Width, IntPtr.Add(datos.Scan0, y * datos.Stride),
                                limites.Width);
                        }
                    }
                }
                finally
                {
                    mapa.UnlockBits(datos);
                }
            }

            private Rectangle Destino(Rectangle? ventana)
            {
                return ventana.HasValue ? Rectangle.Intersect(limites, ventana.Value) : limites;
            }

            private void Pintar(int x, int y, int argb, Rectangle destino)
            {
                if (destino.Contains(x, y))
                {
                    pixeles[y * limites.Width + x] = argb;
                }
            }
        }
    }
}
