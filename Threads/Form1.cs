using System.Threading;
namespace Threads
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            Thread hilo = new Thread(new ThreadStart(ColorRojo));
            hilo.Start();
        }

        private void ColorRojo()
        {
            int intensidad = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    intensidad++;
                    if (intensidad == 256)
                    {
                        aumentar = false;
                        intensidad = 255;

                    }
                    else
                    {
                        intensidad--;
                        if (intensidad == -1)
                        {
                            aumentar = true;
                            intensidad = 0;
                        }
                    }
                }

                pcbColor.BackColor = Color.FromArgb(intensidad, 0, 0);

                Thread.Sleep(10);
            }
        }
        private void ColorVerde()
        {
            int intensidad = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    intensidad++;
                    if (intensidad == 256)
                    {
                        aumentar = false;
                        intensidad = 255;
                    }
                    else
                    {
                        intensidad--;
                        if (intensidad == -1)
                        {
                            aumentar = true;
                            intensidad = 0;
                        }
                    }
                }
                pcbColor.BackColor = Color.FromArgb(0, intensidad, 0);
                Thread.Sleep(10);
            }
        }
        private void ColorAzul()
        {
            int intensidad = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    intensidad++;
                    if (intensidad == 256)
                    {
                        aumentar = false;
                        intensidad = 255;
                    }
                    else
                    {
                        intensidad--;
                        if (intensidad == -1)
                        {
                            aumentar = true;
                            intensidad = 0;
                        }
                    }
                }
                pcbColor.BackColor = Color.FromArgb(0, 0, intensidad);
                Thread.Sleep(10);
            }
        }
    }
}
