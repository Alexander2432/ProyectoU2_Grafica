using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace SimuladorCircuitos
{
    public partial class FormularioPrincipal : Form
    {
        private enum Herramienta
        {
            Trayectoria,
            Linea,
            Circulo,
            Elipse,
            Poligono,
            Recorte
        }

        private readonly List<Point> vertices = new List<Point>();
        private readonly Stopwatch reloj = new Stopwatch();
        private Escena escena;
        private Bitmap mapaLienzo;
        private Bitmap mapaPerspectiva;
        private Point? inicioArrastre;
        private Point cursor;
        private int controlArrastrado = -1;
        private bool agregarControlAlSoltar;

        public FormularioPrincipal()
        {
            InitializeComponent();
        }

        private Herramienta HerramientaActual
        {
            get { return (Herramienta)selectorHerramienta.SelectedIndex; }
        }

        private void FormularioPrincipal_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            selectorHerramienta.SelectedIndex = 0;
            selectorTrayectoria.SelectedIndex = 0;
            escena = new Escena();
            ActualizarInterfaz();
            DibujarVista();
        }

        private void CambiarHerramienta(object sender, EventArgs e)
        {
            if (escena == null)
                return;

            CancelarGesto();
            ActualizarInterfaz();
            DibujarVista();
        }

        private void CambiarTrayectoria(object sender, EventArgs e)
        {
            if (escena == null)
                return;

            Pausar();
            escena.TipoTrayectoria = (TipoTrayectoria)selectorTrayectoria.SelectedIndex;
            ActualizarInterfaz();
            DibujarVista();
        }

        private void Lienzo_MouseDown(object sender, MouseEventArgs e)
        {
            if (escena == null)
                return;

            cursor = e.Location;
            if (HerramientaActual == Herramienta.Poligono)
            {
                if (e.Button == MouseButtons.Right && vertices.Count >= 3)
                {
                    escena.AgregarFigura(TipoPrimitiva.Poligono, vertices.ToArray());
                    vertices.Clear();
                }
                else if (e.Button == MouseButtons.Left &&
                         (vertices.Count == 0 || cursor != vertices[vertices.Count - 1]))
                {
                    vertices.Add(cursor);
                }
            }
            else if (e.Button == MouseButtons.Left)
            {
                if (HerramientaActual == Herramienta.Trayectoria)
                {
                    Pausar();
                    controlArrastrado = BuscarControl(cursor);
                    if (controlArrastrado < 0)
                    {
                        agregarControlAlSoltar = true;
                    }
                    else
                    {
                        lienzo.Capture = true;
                    }
                }
                else
                {
                    inicioArrastre = cursor;
                    lienzo.Capture = true;
                }
            }

            ActualizarInterfaz();
            DibujarVista();
        }

        private void Lienzo_MouseMove(object sender, MouseEventArgs e)
        {
            if (escena == null)
                return;

            cursor = new Point(
                Math.Max(0, Math.Min(lienzo.Width - 1, e.X)),
                Math.Max(0, Math.Min(lienzo.Height - 1, e.Y)));
            if (controlArrastrado >= 0)
            {
                escena.MoverControl(controlArrastrado, cursor);
                ActualizarInterfaz();
            }

            if (controlArrastrado >= 0 || inicioArrastre.HasValue || vertices.Count > 0)
                DibujarVista();
        }

        private void Lienzo_MouseUp(object sender, MouseEventArgs e)
        {
            if (escena == null || e.Button != MouseButtons.Left)
                return;

            if (inicioArrastre.HasValue)
            {
                cursor = new Point(
                    Math.Max(0, Math.Min(lienzo.Width - 1, e.X)),
                    Math.Max(0, Math.Min(lienzo.Height - 1, e.Y)));
                Point inicio = inicioArrastre.Value;
                Rectangle limites = Caja(inicio, cursor);
                if (HerramientaActual == Herramienta.Recorte)
                {
                    if (limites.Width > 0 && limites.Height > 0)
                        escena.VentanaRecorte = limites;
                }
                else if (inicio != cursor)
                {
                    escena.AgregarFigura(PrimitivaActual(), new[] { inicio, cursor });
                }
            }

            if (agregarControlAlSoltar)
            {
                cursor = new Point(
                    Math.Max(0, Math.Min(lienzo.Width - 1, e.X)),
                    Math.Max(0, Math.Min(lienzo.Height - 1, e.Y)));
                escena.AgregarControl(cursor);
                agregarControlAlSoltar = false;
            }

            inicioArrastre = null;
            controlArrastrado = -1;
            if (lienzo.Capture)
                lienzo.Capture = false;
            ActualizarInterfaz();
            DibujarVista();
        }

        private void Lienzo_MouseCaptureChanged(object sender, EventArgs e)
        {
            if (!lienzo.Capture && (inicioArrastre.HasValue || controlArrastrado >= 0))
            {
                inicioArrastre = null;
                controlArrastrado = -1;
                DibujarVista();
            }
        }

        private int BuscarControl(Point punto)
        {
            int indice = -1;
            float distanciaMinima = 9 * 9;
            for (int i = escena.Controles.Count - 1; i >= 0; i--)
            {
                PointF control = escena.Controles[i];
                float dx = control.X - punto.X;
                float dy = control.Y - punto.Y;
                float distancia = dx * dx + dy * dy;
                if (distancia < distanciaMinima)
                {
                    distanciaMinima = distancia;
                    indice = i;
                }
            }

            return indice;
        }

        private void CancelarGesto()
        {
            vertices.Clear();
            inicioArrastre = null;
            controlArrastrado = -1;
            agregarControlAlSoltar = false;
            lienzo.Capture = false;
        }

        private void FormularioPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && escena != null)
            {
                CancelarGesto();
                DibujarVista();
                e.Handled = true;
            }
        }

        private TipoPrimitiva PrimitivaActual()
        {
            switch (HerramientaActual)
            {
                case Herramienta.Linea: return TipoPrimitiva.Linea;
                case Herramienta.Circulo: return TipoPrimitiva.Circulo;
                case Herramienta.Elipse: return TipoPrimitiva.Elipse;
                default: return TipoPrimitiva.Poligono;
            }
        }

        private static Rectangle Caja(Point inicio, Point fin)
        {
            return Rectangle.FromLTRB(
                Math.Min(inicio.X, fin.X), Math.Min(inicio.Y, fin.Y),
                Math.Max(inicio.X, fin.X), Math.Max(inicio.Y, fin.Y));
        }

        private void BorrarPuntos(object sender, EventArgs e)
        {
            Pausar();
            escena.LimpiarControles();
            ActualizarInterfaz();
            DibujarVista();
        }

        private void QuitarRecorte(object sender, EventArgs e)
        {
            escena.VentanaRecorte = null;
            ActualizarInterfaz();
            DibujarVista();
        }

        private void IniciarSimulacion(object sender, EventArgs e)
        {
            if (!escena.TieneTrayectoria)
                return;

            if (escena.AlFinal)
                escena.ReiniciarVehiculo();

            reloj.Restart();
            temporizador.Start();
            ActualizarInterfaz();
            DibujarVista();
        }

        private void PausarSimulacion(object sender, EventArgs e)
        {
            Pausar();
            ActualizarInterfaz();
        }

        private void Pausar()
        {
            temporizador.Stop();
            reloj.Reset();
        }

        private void ReiniciarSimulacion(object sender, EventArgs e)
        {
            Pausar();
            escena.ReiniciarVehiculo();
            ActualizarInterfaz();
            DibujarVista();
        }

        private void Temporizador_Tick(object sender, EventArgs e)
        {
            float segundos = (float)Math.Min(reloj.Elapsed.TotalSeconds, 0.1);
            reloj.Restart();
            if (!escena.Avanzar(velocidad.Value * segundos))
            {
                Pausar();
                ActualizarInterfaz();
            }

            DibujarVista();
        }

        private void ActualizarVelocidad(object sender, EventArgs e)
        {
            valorVelocidad.Text = velocidad.Value + " px/s";
        }

        private void ActualizarInterfaz()
        {
            switch (HerramientaActual)
            {
                case Herramienta.Linea:
                    ayudaHerramienta.Text = "Arrastra desde el inicio de la línea hasta el extremo.";
                    break;
                case Herramienta.Circulo:
                    ayudaHerramienta.Text = "Arrastra desde el centro hasta el borde del círculo.";
                    break;
                case Herramienta.Elipse:
                    ayudaHerramienta.Text = "Arrastra entre las esquinas del rectángulo que contiene la elipse.";
                    break;
                case Herramienta.Poligono:
                    ayudaHerramienta.Text = "Marca 3 o más vértices. Haz clic derecho para cerrar y rellenar.";
                    break;
                case Herramienta.Recorte:
                    ayudaHerramienta.Text = "Arrastra para definir el área visible de las líneas y los polígonos.";
                    break;
                default:
                    ayudaHerramienta.Text = "Haz clic para añadir puntos y arrástralos para cambiar la ruta.";
                    break;
            }

            int cantidad = escena.Controles.Count;
            estadoTrayectoria.Text = cantidad == 1 ? "1 punto de control" : cantidad + " puntos de control";
            botonBorrarPuntos.Enabled = cantidad > 0;
            botonQuitarRecorte.Enabled = escena.VentanaRecorte.HasValue;
            botonIniciar.Enabled = escena.TieneTrayectoria && !temporizador.Enabled;
            botonPausar.Enabled = temporizador.Enabled;
            botonReiniciar.Enabled = escena.TieneTrayectoria;

            if (temporizador.Enabled)
                estadoSimulacion.Text = "En movimiento";
            else if (escena.AlFinal)
                estadoSimulacion.Text = "Recorrido finalizado";
            else if (escena.TieneTrayectoria)
                estadoSimulacion.Text = "En pausa";
            else
                estadoSimulacion.Text = "Añade dos puntos para simular";
        }

        private void VistaCambiada(object sender, EventArgs e)
        {
            DibujarVista();
        }

        private void DibujarVista()
        {
            if (escena == null || IsDisposed || Disposing)
                return;

            bool vista3D = vistas.SelectedTab == paginaPerspectiva;
            PictureBox superficie = vista3D ? perspectiva : lienzo;
            if (superficie.Width < 2 || superficie.Height < 2)
                return;

            ref Bitmap mapaActual = ref (vista3D ? ref mapaPerspectiva : ref mapaLienzo);
            if (mapaActual == null || mapaActual.Width != superficie.ClientSize.Width ||
                mapaActual.Height != superficie.ClientSize.Height)
            {
                Bitmap anterior = mapaActual;
                mapaActual = new Bitmap(superficie.ClientSize.Width, superficie.ClientSize.Height);
                superficie.Image = mapaActual;
                if (anterior != null)
                    anterior.Dispose();
            }

            if (vista3D)
            {
                escena.DibujarPerspectiva(mapaActual);
                superficie.Invalidate();
                return;
            }

            if (inicioArrastre.HasValue && HerramientaActual == Herramienta.Recorte)
                escena.Dibujar(mapaActual, recorteTemporal: Caja(inicioArrastre.Value, cursor));
            else if (inicioArrastre.HasValue)
                escena.Dibujar(mapaActual, PrimitivaActual(), new[] { inicioArrastre.Value, cursor });
            else if (vertices.Count > 0)
            {
                var temporal = new List<Point>(vertices) { cursor };
                escena.Dibujar(mapaActual, TipoPrimitiva.Poligono, temporal);
            }
            else
                escena.Dibujar(mapaActual);

            superficie.Invalidate();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Pausar();
            LiberarImagen(lienzo, ref mapaLienzo);
            LiberarImagen(perspectiva, ref mapaPerspectiva);
            base.OnFormClosed(e);
        }

        private static void LiberarImagen(PictureBox superficie, ref Bitmap mapa)
        {
            superficie.Image = null;
            if (mapa != null)
            {
                mapa.Dispose();
                mapa = null;
            }
        }
    }
}
