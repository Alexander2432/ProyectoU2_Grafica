namespace SimuladorCircuitos
{
    partial class FormularioPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.encabezado = new System.Windows.Forms.Panel();
            this.titulo = new System.Windows.Forms.Label();
            this.descripcion = new System.Windows.Forms.Label();
            this.barraSimulacion = new System.Windows.Forms.Panel();
            this.botonIniciar = new System.Windows.Forms.Button();
            this.botonPausar = new System.Windows.Forms.Button();
            this.botonReiniciar = new System.Windows.Forms.Button();
            this.estadoSimulacion = new System.Windows.Forms.Label();
            this.etiquetaVelocidad = new System.Windows.Forms.Label();
            this.valorVelocidad = new System.Windows.Forms.Label();
            this.velocidad = new System.Windows.Forms.TrackBar();
            this.barraHerramientas = new System.Windows.Forms.Panel();
            this.tituloCircuito = new System.Windows.Forms.Label();
            this.etiquetaHerramienta = new System.Windows.Forms.Label();
            this.selectorHerramienta = new System.Windows.Forms.ComboBox();
            this.ayudaHerramienta = new System.Windows.Forms.Label();
            this.botonQuitarRecorte = new System.Windows.Forms.Button();
            this.tituloTrayectoria = new System.Windows.Forms.Label();
            this.etiquetaCurva = new System.Windows.Forms.Label();
            this.selectorTrayectoria = new System.Windows.Forms.ComboBox();
            this.estadoTrayectoria = new System.Windows.Forms.Label();
            this.botonBorrarPuntos = new System.Windows.Forms.Button();
            this.espacioTrabajo = new System.Windows.Forms.Panel();
            this.vistas = new System.Windows.Forms.TabControl();
            this.paginaDiseno = new System.Windows.Forms.TabPage();
            this.paginaPerspectiva = new System.Windows.Forms.TabPage();
            this.lienzo = new System.Windows.Forms.PictureBox();
            this.perspectiva = new System.Windows.Forms.PictureBox();
            this.temporizador = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.velocidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lienzo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.perspectiva)).BeginInit();
            this.encabezado.SuspendLayout();
            this.barraSimulacion.SuspendLayout();
            this.barraHerramientas.SuspendLayout();
            this.espacioTrabajo.SuspendLayout();
            this.vistas.SuspendLayout();
            this.paginaDiseno.SuspendLayout();
            this.paginaPerspectiva.SuspendLayout();
            this.SuspendLayout();
            // encabezado
            this.encabezado.Controls.Add(this.titulo);
            this.encabezado.Controls.Add(this.descripcion);
            this.encabezado.Name = "encabezado";
            this.encabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.encabezado.Size = new System.Drawing.Size(1120, 78);
            this.encabezado.BackColor = System.Drawing.Color.White;
            this.encabezado.TabIndex = 3;
            // titulo
            this.titulo.Name = "titulo";
            this.titulo.Location = new System.Drawing.Point(22, 11);
            this.titulo.Size = new System.Drawing.Size(620, 37);
            this.titulo.Text = "Simulador de circuitos";
            this.titulo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.titulo.UseMnemonic = false;
            this.titulo.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.titulo.TabIndex = 0;
            // descripcion
            this.descripcion.Name = "descripcion";
            this.descripcion.Location = new System.Drawing.Point(24, 49);
            this.descripcion.Size = new System.Drawing.Size(570, 21);
            this.descripcion.Text = "Dibuja un circuito y recorre su trayectoria.";
            this.descripcion.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.descripcion.UseMnemonic = false;
            this.descripcion.TabIndex = 1;
            // barraSimulacion
            this.barraSimulacion.Controls.Add(this.botonIniciar);
            this.barraSimulacion.Controls.Add(this.botonPausar);
            this.barraSimulacion.Controls.Add(this.botonReiniciar);
            this.barraSimulacion.Controls.Add(this.estadoSimulacion);
            this.barraSimulacion.Controls.Add(this.etiquetaVelocidad);
            this.barraSimulacion.Controls.Add(this.valorVelocidad);
            this.barraSimulacion.Controls.Add(this.velocidad);
            this.barraSimulacion.Name = "barraSimulacion";
            this.barraSimulacion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barraSimulacion.Size = new System.Drawing.Size(1120, 76);
            this.barraSimulacion.BackColor = System.Drawing.Color.White;
            this.barraSimulacion.TabIndex = 2;
            // botonIniciar
            this.botonIniciar.Name = "botonIniciar";
            this.botonIniciar.Location = new System.Drawing.Point(24, 21);
            this.botonIniciar.Size = new System.Drawing.Size(88, 34);
            this.botonIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonIniciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 85, 180);
            this.botonIniciar.BackColor = System.Drawing.Color.FromArgb(37, 85, 180);
            this.botonIniciar.ForeColor = System.Drawing.Color.White;
            this.botonIniciar.UseVisualStyleBackColor = false;
            this.botonIniciar.Text = "Iniciar";
            this.botonIniciar.Enabled = false;
            this.botonIniciar.Click += new System.EventHandler(this.IniciarSimulacion);
            this.botonIniciar.TabIndex = 0;
            // botonPausar
            this.botonPausar.Name = "botonPausar";
            this.botonPausar.Location = new System.Drawing.Point(120, 21);
            this.botonPausar.Size = new System.Drawing.Size(88, 34);
            this.botonPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonPausar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.botonPausar.BackColor = System.Drawing.Color.White;
            this.botonPausar.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.botonPausar.UseVisualStyleBackColor = false;
            this.botonPausar.Text = "Pausar";
            this.botonPausar.Enabled = false;
            this.botonPausar.Click += new System.EventHandler(this.PausarSimulacion);
            this.botonPausar.TabIndex = 1;
            // botonReiniciar
            this.botonReiniciar.Name = "botonReiniciar";
            this.botonReiniciar.Location = new System.Drawing.Point(216, 21);
            this.botonReiniciar.Size = new System.Drawing.Size(88, 34);
            this.botonReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonReiniciar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.botonReiniciar.BackColor = System.Drawing.Color.White;
            this.botonReiniciar.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.botonReiniciar.UseVisualStyleBackColor = false;
            this.botonReiniciar.Text = "Reiniciar";
            this.botonReiniciar.Enabled = false;
            this.botonReiniciar.Click += new System.EventHandler(this.ReiniciarSimulacion);
            this.botonReiniciar.TabIndex = 2;
            // estadoSimulacion
            this.estadoSimulacion.Name = "estadoSimulacion";
            this.estadoSimulacion.Location = new System.Drawing.Point(322, 27);
            this.estadoSimulacion.Size = new System.Drawing.Size(236, 23);
            this.estadoSimulacion.Text = "Añade dos puntos para simular";
            this.estadoSimulacion.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.estadoSimulacion.UseMnemonic = false;
            this.estadoSimulacion.TabIndex = 3;
            // etiquetaVelocidad
            this.etiquetaVelocidad.Name = "etiquetaVelocidad";
            this.etiquetaVelocidad.Location = new System.Drawing.Point(791, 10);
            this.etiquetaVelocidad.Size = new System.Drawing.Size(120, 20);
            this.etiquetaVelocidad.Text = "Velocidad";
            this.etiquetaVelocidad.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.etiquetaVelocidad.UseMnemonic = false;
            this.etiquetaVelocidad.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.etiquetaVelocidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.etiquetaVelocidad.TabIndex = 4;
            // valorVelocidad
            this.valorVelocidad.Name = "valorVelocidad";
            this.valorVelocidad.Location = new System.Drawing.Point(1006, 10);
            this.valorVelocidad.Size = new System.Drawing.Size(90, 20);
            this.valorVelocidad.Text = "120 px/s";
            this.valorVelocidad.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.valorVelocidad.UseMnemonic = false;
            this.valorVelocidad.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.valorVelocidad.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.valorVelocidad.TabIndex = 5;
            // velocidad
            this.velocidad.Name = "velocidad";
            this.velocidad.Location = new System.Drawing.Point(786, 31);
            this.velocidad.Size = new System.Drawing.Size(317, 35);
            this.velocidad.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.velocidad.AutoSize = false;
            this.velocidad.Minimum = 20;
            this.velocidad.Maximum = 300;
            this.velocidad.Value = 120;
            this.velocidad.SmallChange = 10;
            this.velocidad.LargeChange = 40;
            this.velocidad.TickStyle = System.Windows.Forms.TickStyle.None;
            this.velocidad.AccessibleName = "Velocidad en píxeles por segundo";
            this.velocidad.ValueChanged += new System.EventHandler(this.ActualizarVelocidad);
            this.velocidad.TabIndex = 6;
            // barraHerramientas
            this.barraHerramientas.Controls.Add(this.tituloCircuito);
            this.barraHerramientas.Controls.Add(this.etiquetaHerramienta);
            this.barraHerramientas.Controls.Add(this.selectorHerramienta);
            this.barraHerramientas.Controls.Add(this.ayudaHerramienta);
            this.barraHerramientas.Controls.Add(this.botonQuitarRecorte);
            this.barraHerramientas.Controls.Add(this.tituloTrayectoria);
            this.barraHerramientas.Controls.Add(this.etiquetaCurva);
            this.barraHerramientas.Controls.Add(this.selectorTrayectoria);
            this.barraHerramientas.Controls.Add(this.estadoTrayectoria);
            this.barraHerramientas.Controls.Add(this.botonBorrarPuntos);
            this.barraHerramientas.Name = "barraHerramientas";
            this.barraHerramientas.Dock = System.Windows.Forms.DockStyle.Left;
            this.barraHerramientas.Size = new System.Drawing.Size(248, 566);
            this.barraHerramientas.BackColor = System.Drawing.Color.White;
            this.barraHerramientas.TabIndex = 1;
            // tituloCircuito
            this.tituloCircuito.Name = "tituloCircuito";
            this.tituloCircuito.Location = new System.Drawing.Point(22, 22);
            this.tituloCircuito.Size = new System.Drawing.Size(204, 31);
            this.tituloCircuito.Text = "Circuito";
            this.tituloCircuito.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.tituloCircuito.UseMnemonic = false;
            this.tituloCircuito.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.tituloCircuito.TabIndex = 0;
            // etiquetaHerramienta
            this.etiquetaHerramienta.Name = "etiquetaHerramienta";
            this.etiquetaHerramienta.Location = new System.Drawing.Point(23, 62);
            this.etiquetaHerramienta.Size = new System.Drawing.Size(203, 20);
            this.etiquetaHerramienta.Text = "Herramienta";
            this.etiquetaHerramienta.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.etiquetaHerramienta.UseMnemonic = false;
            this.etiquetaHerramienta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.etiquetaHerramienta.TabIndex = 1;
            // selectorHerramienta
            this.selectorHerramienta.Name = "selectorHerramienta";
            this.selectorHerramienta.Location = new System.Drawing.Point(22, 85);
            this.selectorHerramienta.Size = new System.Drawing.Size(204, 28);
            this.selectorHerramienta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.selectorHerramienta.FormattingEnabled = true;
            this.selectorHerramienta.Items.AddRange(new object[] {
                "Puntos de trayectoria",
                "Línea",
                "Círculo",
                "Elipse",
                "Polígono",
                "Ventana de recorte"
            });
            this.selectorHerramienta.SelectedIndex = 0;
            this.selectorHerramienta.SelectedIndexChanged += new System.EventHandler(this.CambiarHerramienta);
            this.selectorHerramienta.TabIndex = 2;
            // ayudaHerramienta
            this.ayudaHerramienta.Name = "ayudaHerramienta";
            this.ayudaHerramienta.Location = new System.Drawing.Point(22, 122);
            this.ayudaHerramienta.Size = new System.Drawing.Size(204, 63);
            this.ayudaHerramienta.Text = "Haz clic para añadir puntos y arrástralos para cambiar la ruta.";
            this.ayudaHerramienta.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.ayudaHerramienta.UseMnemonic = false;
            this.ayudaHerramienta.TabIndex = 3;
            // botonQuitarRecorte
            this.botonQuitarRecorte.Name = "botonQuitarRecorte";
            this.botonQuitarRecorte.Location = new System.Drawing.Point(22, 186);
            this.botonQuitarRecorte.Size = new System.Drawing.Size(204, 34);
            this.botonQuitarRecorte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonQuitarRecorte.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.botonQuitarRecorte.BackColor = System.Drawing.Color.White;
            this.botonQuitarRecorte.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.botonQuitarRecorte.UseVisualStyleBackColor = false;
            this.botonQuitarRecorte.Text = "Quitar recorte";
            this.botonQuitarRecorte.Enabled = false;
            this.botonQuitarRecorte.Click += new System.EventHandler(this.QuitarRecorte);
            this.botonQuitarRecorte.TabIndex = 4;
            // tituloTrayectoria
            this.tituloTrayectoria.Name = "tituloTrayectoria";
            this.tituloTrayectoria.Location = new System.Drawing.Point(22, 245);
            this.tituloTrayectoria.Size = new System.Drawing.Size(204, 31);
            this.tituloTrayectoria.Text = "Trayectoria";
            this.tituloTrayectoria.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.tituloTrayectoria.UseMnemonic = false;
            this.tituloTrayectoria.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.tituloTrayectoria.TabIndex = 5;
            // etiquetaCurva
            this.etiquetaCurva.Name = "etiquetaCurva";
            this.etiquetaCurva.Location = new System.Drawing.Point(23, 286);
            this.etiquetaCurva.Size = new System.Drawing.Size(203, 20);
            this.etiquetaCurva.Text = "Tipo de trayectoria";
            this.etiquetaCurva.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.etiquetaCurva.UseMnemonic = false;
            this.etiquetaCurva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.etiquetaCurva.TabIndex = 6;
            // selectorTrayectoria
            this.selectorTrayectoria.Name = "selectorTrayectoria";
            this.selectorTrayectoria.Location = new System.Drawing.Point(22, 309);
            this.selectorTrayectoria.Size = new System.Drawing.Size(204, 28);
            this.selectorTrayectoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.selectorTrayectoria.FormattingEnabled = true;
            this.selectorTrayectoria.Items.AddRange(new object[] {
                "Recta (por tramos)",
                "Bézier",
                "B-Spline"
            });
            this.selectorTrayectoria.SelectedIndex = 0;
            this.selectorTrayectoria.SelectedIndexChanged += new System.EventHandler(this.CambiarTrayectoria);
            this.selectorTrayectoria.TabIndex = 7;
            // estadoTrayectoria
            this.estadoTrayectoria.Name = "estadoTrayectoria";
            this.estadoTrayectoria.Location = new System.Drawing.Point(23, 346);
            this.estadoTrayectoria.Size = new System.Drawing.Size(203, 22);
            this.estadoTrayectoria.Text = "0 puntos de control";
            this.estadoTrayectoria.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.estadoTrayectoria.UseMnemonic = false;
            this.estadoTrayectoria.TabIndex = 8;
            // botonBorrarPuntos
            this.botonBorrarPuntos.Name = "botonBorrarPuntos";
            this.botonBorrarPuntos.Location = new System.Drawing.Point(22, 378);
            this.botonBorrarPuntos.Size = new System.Drawing.Size(204, 34);
            this.botonBorrarPuntos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonBorrarPuntos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.botonBorrarPuntos.BackColor = System.Drawing.Color.White;
            this.botonBorrarPuntos.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.botonBorrarPuntos.UseVisualStyleBackColor = false;
            this.botonBorrarPuntos.Text = "Borrar puntos";
            this.botonBorrarPuntos.Enabled = false;
            this.botonBorrarPuntos.Click += new System.EventHandler(this.BorrarPuntos);
            this.botonBorrarPuntos.TabIndex = 9;
            // espacioTrabajo
            this.espacioTrabajo.Controls.Add(this.vistas);
            this.espacioTrabajo.Name = "espacioTrabajo";
            this.espacioTrabajo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.espacioTrabajo.Padding = new System.Windows.Forms.Padding(14, 14, 18, 14);
            this.espacioTrabajo.BackColor = System.Drawing.Color.FromArgb(232, 238, 245);
            this.espacioTrabajo.TabIndex = 0;
            // vistas
            this.vistas.Controls.Add(this.paginaDiseno);
            this.vistas.Controls.Add(this.paginaPerspectiva);
            this.vistas.Name = "vistas";
            this.vistas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vistas.SelectedIndex = 0;
            this.vistas.Padding = new System.Drawing.Point(15, 6);
            this.vistas.SelectedIndexChanged += new System.EventHandler(this.VistaCambiada);
            this.vistas.TabIndex = 0;
            // paginaDiseno
            this.paginaDiseno.Controls.Add(this.lienzo);
            this.paginaDiseno.Name = "paginaDiseno";
            this.paginaDiseno.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.paginaDiseno.Text = "Diseño";
            this.paginaDiseno.TabIndex = 0;
            // paginaPerspectiva
            this.paginaPerspectiva.Controls.Add(this.perspectiva);
            this.paginaPerspectiva.Name = "paginaPerspectiva";
            this.paginaPerspectiva.BackColor = System.Drawing.Color.FromArgb(234, 243, 248);
            this.paginaPerspectiva.Text = "Perspectiva 3D";
            this.paginaPerspectiva.TabIndex = 1;
            // lienzo
            this.lienzo.Name = "lienzo";
            this.lienzo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lienzo.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.lienzo.TabStop = false;
            this.lienzo.Cursor = System.Windows.Forms.Cursors.Cross;
            this.lienzo.AccessibleName = "Lienzo de diseño";
            this.lienzo.Resize += new System.EventHandler(this.VistaCambiada);
            this.lienzo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Lienzo_MouseDown);
            this.lienzo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Lienzo_MouseMove);
            this.lienzo.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Lienzo_MouseUp);
            this.lienzo.MouseCaptureChanged += new System.EventHandler(this.Lienzo_MouseCaptureChanged);
            this.lienzo.TabIndex = 0;
            // perspectiva
            this.perspectiva.Name = "perspectiva";
            this.perspectiva.Dock = System.Windows.Forms.DockStyle.Fill;
            this.perspectiva.BackColor = System.Drawing.Color.FromArgb(234, 243, 248);
            this.perspectiva.TabStop = false;
            this.perspectiva.AccessibleName = "Vista del tramo en perspectiva";
            this.perspectiva.Resize += new System.EventHandler(this.VistaCambiada);
            this.perspectiva.TabIndex = 0;
            // temporizador
            this.temporizador.Interval = 20;
            this.temporizador.Tick += new System.EventHandler(this.Temporizador_Tick);
            // FormularioPrincipal
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.MinimumSize = new System.Drawing.Size(910, 590);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.espacioTrabajo);
            this.Controls.Add(this.barraHerramientas);
            this.Controls.Add(this.barraSimulacion);
            this.Controls.Add(this.encabezado);
            this.KeyPreview = true;
            this.Name = "FormularioPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simulador de circuitos";
            this.Load += new System.EventHandler(this.FormularioPrincipal_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormularioPrincipal_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.perspectiva)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lienzo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.velocidad)).EndInit();
            this.paginaPerspectiva.ResumeLayout(true);
            this.paginaDiseno.ResumeLayout(true);
            this.vistas.ResumeLayout(true);
            this.espacioTrabajo.ResumeLayout(true);
            this.barraHerramientas.ResumeLayout(true);
            this.barraSimulacion.ResumeLayout(true);
            this.encabezado.ResumeLayout(true);
            this.ResumeLayout(true);
        }

        #endregion

        private System.Windows.Forms.Panel encabezado;
        private System.Windows.Forms.Label titulo;
        private System.Windows.Forms.Label descripcion;
        private System.Windows.Forms.Panel barraSimulacion;
        private System.Windows.Forms.Button botonIniciar;
        private System.Windows.Forms.Button botonPausar;
        private System.Windows.Forms.Button botonReiniciar;
        private System.Windows.Forms.Label estadoSimulacion;
        private System.Windows.Forms.Label etiquetaVelocidad;
        private System.Windows.Forms.Label valorVelocidad;
        private System.Windows.Forms.TrackBar velocidad;
        private System.Windows.Forms.Panel barraHerramientas;
        private System.Windows.Forms.Label tituloCircuito;
        private System.Windows.Forms.Label etiquetaHerramienta;
        private System.Windows.Forms.ComboBox selectorHerramienta;
        private System.Windows.Forms.Label ayudaHerramienta;
        private System.Windows.Forms.Button botonQuitarRecorte;
        private System.Windows.Forms.Label tituloTrayectoria;
        private System.Windows.Forms.Label etiquetaCurva;
        private System.Windows.Forms.ComboBox selectorTrayectoria;
        private System.Windows.Forms.Label estadoTrayectoria;
        private System.Windows.Forms.Button botonBorrarPuntos;
        private System.Windows.Forms.Panel espacioTrabajo;
        private System.Windows.Forms.TabControl vistas;
        private System.Windows.Forms.TabPage paginaDiseno;
        private System.Windows.Forms.TabPage paginaPerspectiva;
        private System.Windows.Forms.PictureBox lienzo;
        private System.Windows.Forms.PictureBox perspectiva;
        private System.Windows.Forms.Timer temporizador;
    }
}
