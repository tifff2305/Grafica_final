using GraficaFinal.Modelos;
using OpenTK.Graphics;

namespace GraficaFinal.Objetos
{
    public class Computadora : Objeto
    {
        public Computadora()
        {
            CrearComputadora();
        }

        private void CrearComputadora()
        {
            CrearMonitor();
            CrearCase();
            CrearTeclado();
        }

        private void CrearMonitor()
        {
            var parteMonitor = new Parte();

            // Marco del monitor (gris)
            CrearPrisma(parteMonitor, new Vertice(0f, 0.3f, -1.2f), new Vertice(2.8f, 1.6f, 0.2f), Color4.Gray, "Marco");

            // Pantalla (blanco/azul claro)
            CrearPrisma(parteMonitor, new Vertice(0f, 0.3f, -1.1f), new Vertice(2.4f, 1.35f, 0.05f), Color4.LightBlue, "Pantalla");

            AddParte("Monitor", parteMonitor);
        }

        private void CrearCase()
        {
            var parteCase = new Parte();

            // Case principal (gris oscuro)
            CrearPrisma(parteCase, new Vertice(2.0f, 0.0f, -0.5f), new Vertice(0.8f, 2.4f, 1.0f), Color4.DarkGray, "Case");

            AddParte("Case", parteCase);
        }

        private void CrearTeclado()
        {
            var parteTeclado = new Parte();

            // Teclado (negro)
            CrearPrisma(parteTeclado, new Vertice(0f, -0.8f, -0.5f), new Vertice(2.0f, 0.1f, 0.6f), Color4.Black, "Teclado");

            AddParte("Teclado", parteTeclado);
        }

        private void CrearPrisma(Parte parte, Vertice centro, Vertice tamano, Color4 color, string sufijo)
        {
            float x = centro.X, y = centro.Y, z = centro.Z;
            float w = tamano.X / 2, h = tamano.Y / 2, d = tamano.Z / 2;

            // Cara frontal
            var caraFrontal = new Cara();
            caraFrontal.AddVertice("v1", new Vertice(x - w, y - h, z + d));
            caraFrontal.AddVertice("v2", new Vertice(x + w, y - h, z + d));
            caraFrontal.AddVertice("v3", new Vertice(x + w, y + h, z + d));
            caraFrontal.AddVertice("v4", new Vertice(x - w, y + h, z + d));
            caraFrontal.Color = color;
            parte.AddCara($"frontal_{sufijo}", caraFrontal);

            // Cara trasera
            var caraTrasera = new Cara();
            caraTrasera.AddVertice("v1", new Vertice(x - w, y - h, z - d));
            caraTrasera.AddVertice("v2", new Vertice(x - w, y + h, z - d));
            caraTrasera.AddVertice("v3", new Vertice(x + w, y + h, z - d));
            caraTrasera.AddVertice("v4", new Vertice(x + w, y - h, z - d));
            caraTrasera.Color = new Color4(color.R * 0.8f, color.G * 0.8f, color.B * 0.8f, color.A);
            parte.AddCara($"trasera_{sufijo}", caraTrasera);

            // Cara superior
            var caraSuperior = new Cara();
            caraSuperior.AddVertice("v1", new Vertice(x - w, y + h, z - d));
            caraSuperior.AddVertice("v2", new Vertice(x - w, y + h, z + d));
            caraSuperior.AddVertice("v3", new Vertice(x + w, y + h, z + d));
            caraSuperior.AddVertice("v4", new Vertice(x + w, y + h, z - d));
            caraSuperior.Color = new Color4(color.R * 0.7f, color.G * 0.7f, color.B * 0.7f, color.A);
            parte.AddCara($"superior_{sufijo}", caraSuperior);

            // Cara inferior
            var caraInferior = new Cara();
            caraInferior.AddVertice("v1", new Vertice(x - w, y - h, z - d));
            caraInferior.AddVertice("v2", new Vertice(x + w, y - h, z - d));
            caraInferior.AddVertice("v3", new Vertice(x + w, y - h, z + d));
            caraInferior.AddVertice("v4", new Vertice(x - w, y - h, z + d));
            caraInferior.Color = new Color4(color.R * 0.9f, color.G * 0.9f, color.B * 0.9f, color.A);
            parte.AddCara($"inferior_{sufijo}", caraInferior);

            // Cara derecha
            var caraDerecha = new Cara();
            caraDerecha.AddVertice("v1", new Vertice(x + w, y - h, z - d));
            caraDerecha.AddVertice("v2", new Vertice(x + w, y + h, z - d));
            caraDerecha.AddVertice("v3", new Vertice(x + w, y + h, z + d));
            caraDerecha.AddVertice("v4", new Vertice(x + w, y - h, z + d));
            caraDerecha.Color = new Color4(color.R * 0.6f, color.G * 0.6f, color.B * 0.6f, color.A);
            parte.AddCara($"derecha_{sufijo}", caraDerecha);

            // Cara izquierda
            var caraIzquierda = new Cara();
            caraIzquierda.AddVertice("v1", new Vertice(x - w, y - h, z - d));
            caraIzquierda.AddVertice("v2", new Vertice(x - w, y - h, z + d));
            caraIzquierda.AddVertice("v3", new Vertice(x - w, y + h, z + d));
            caraIzquierda.AddVertice("v4", new Vertice(x - w, y + h, z - d));
            caraIzquierda.Color = new Color4(color.R * 0.5f, color.G * 0.5f, color.B * 0.5f, color.A);
            parte.AddCara($"izquierda_{sufijo}", caraIzquierda);
        }
    }
}