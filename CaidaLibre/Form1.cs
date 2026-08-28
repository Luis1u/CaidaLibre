using System;
using System.Drawing;
using System.Windows.Forms;

namespace CaidaLibre
{
    public partial class Form1 : Form
    {
        double velocidadInicial = 0;
        double velFinal = 0;
        double gravedad = 9.81;
        double altura = 0;
        double tiempo = 0;

        private Panel manzanaRoja;
        private Timer timerCaida;
        private double tiempoTranscurrido = 0;
        private DateTime tiempoInicio;

        private int posInicialX = 520;
        private int posInicialY = 360;
        private int posSueloY = 740;

        public Form1()
        {
            InitializeComponent();
            CBODatoConocido.SelectedIndex = 0;

            CrearManzanaVisual();
            ConfigurarTimer();
        }

        private void CrearManzanaVisual()
        {
            manzanaRoja = new Panel
            {
                Size = new Size(16, 16),
                BackColor = Color.Red,
                Location = new Point(posInicialX, posInicialY)
            };

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, manzanaRoja.Width, manzanaRoja.Height);
            manzanaRoja.Region = new Region(path);

            this.Controls.Add(manzanaRoja);
            manzanaRoja.BringToFront();
        }

        private void ConfigurarTimer()
        {
            timerCaida = new Timer();
            timerCaida.Interval = 15;
            timerCaida.Tick += TimerCaida_Tick;
        }

        private void BTNIniciar_Click(object sender, EventArgs e)
        {
            int datoConocido = CBODatoConocido.SelectedIndex;
            double datox = (double)CajaDatoX.Value;

            if (datox <= 0) return;

            if (datoConocido == 0)
            {
                altura = datox;
                velocidadFinaConAltura();
                CalculoTiempoConVelFinal();
            }
            else if (datoConocido == 1)
            {
                tiempo = datox;
                velocidadFinalConTiempo();
                alturaConTiempo();
            }
            else
            {
                velFinal = datox;
                alturaConVelFinal();
                CalculoTiempoConVelFinal();
            }

            TXTResultadoAltura.Text = altura.ToString("F2");
            TXTResultadoVFinal.Text = velFinal.ToString("F2");
            TXTResultadoTiempo.Text = tiempo.ToString("F2");

            ReiniciarManzana();
            tiempoInicio = DateTime.Now;
            timerCaida.Start();
        }

        private void TimerCaida_Tick(object sender, EventArgs e)
        {
            tiempoTranscurrido = (DateTime.Now - tiempoInicio).TotalSeconds;

            if (tiempoTranscurrido >= tiempo)
            {
                tiempoTranscurrido = tiempo;
                manzanaRoja.Location = new Point(posInicialX, posSueloY);
                timerCaida.Stop();
            }
            else
            {
                if (altura > 0)
                {
                    double alturaCaidaActual = (velocidadInicial * tiempoTranscurrido) + (0.5 * gravedad * Math.Pow(tiempoTranscurrido, 2));
                    double fraccionRecorrida = alturaCaidaActual / altura;
                    int distanciaPixeles = posSueloY - posInicialY;
                    int nuevaPosY = posInicialY + (int)(fraccionRecorrida * distanciaPixeles);

                    manzanaRoja.Location = new Point(posInicialX, nuevaPosY);
                }
            }
        }

        private void ReiniciarManzana()
        {
            tiempoTranscurrido = 0;
            manzanaRoja.Location = new Point(posInicialX, posInicialY);
        }

        private void velocidadFinaConAltura()
        {
            velFinal = Math.Sqrt(Math.Pow(velocidadInicial, 2) + (2 * gravedad * altura));
        }

        private void velocidadFinalConTiempo()
        {
            velFinal = velocidadInicial + (gravedad * tiempo);
        }

        private void alturaConTiempo()
        {
            altura = (velocidadInicial * tiempo) + (0.5 * gravedad * Math.Pow(tiempo, 2));
        }

        private void alturaConVelFinal()
        {
            altura = ((Math.Pow(velFinal, 2)) - (Math.Pow(velocidadInicial, 2))) / (2 * gravedad);
        }

        private void CalculoTiempoConVelFinal()
        {
            tiempo = (velFinal - velocidadInicial) / gravedad;
        }

        private void BTNReiniciar_Click_1(object sender, EventArgs e)
        {
            timerCaida.Stop();
            ReiniciarManzana();

            altura = 0;
            tiempo = 0;
            velFinal = 0;

            TXTResultadoAltura.Clear();
            TXTResultadoVFinal.Clear();
            TXTResultadoTiempo.Clear();

            CajaDatoX.Value = 0;
        }
    }
}