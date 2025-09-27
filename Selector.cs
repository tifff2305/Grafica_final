using System;
using OpenTK.Input;
using GraficaFinal.Modelos;

namespace GraficaFinal.Utilidades
{
    public class SelectorPartes
    {
        private Parte? parteSeleccionada;
        private readonly Movimientos movimientosParte = new Movimientos();
        private string nombreParteSeleccionada = "Ninguna";

        // Método principal: procesa el click y selecciona la parte
        public bool ProcesarClick(float mouseX, float mouseY, int windowWidth, int windowHeight, Escenario escenario)
        {
            var puntoClick = ConvertirMouseAMundo(mouseX, mouseY, windowWidth, windowHeight);

            Parte parteEncontrada = null;
            string nombreParteEncontrada = "";
            float distanciaMinima = float.MaxValue;

            // Buscar la parte más cercana al click
            foreach (var (nombreObjeto, objeto) in escenario.Objetos)
            {
                foreach (var (nombreParte, parte) in objeto.Partes)
                {
                    var centro = parte.CalcularCentro();
                    float radio = CalcularRadioParte(parte);
                    float distancia = Distancia2D(puntoClick, centro);

                    if (distancia <= radio && distancia < distanciaMinima)
                    {
                        parteEncontrada = parte;
                        nombreParteEncontrada = nombreParte;
                        distanciaMinima = distancia;
                    }
                }
            }

            if (parteEncontrada != null)
            {
                SeleccionarParte(parteEncontrada, nombreParteEncontrada);
                return true;
            }

            LimpiarSeleccion();
            return false;
        }

        // Convierte coordenadas de mouse a coordenadas en el mundo 3D
        private Vertice ConvertirMouseAMundo(float mouseX, float mouseY, int w, int h) =>
            new Vertice(
                (mouseX / w - 0.5f) * 20,   // Escala X
                (0.5f - mouseY / h) * 15,   // Escala Y
                0                           // Plano Z fijo
            );

        // Calcula distancia 2D (solo X, Y)
        private float Distancia2D(Vertice a, Vertice b)
        {
            float dx = a.X - b.X, dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        // Calcula radio aproximado de una parte (tamaño)
        private float CalcularRadioParte(Parte parte)
        {
            if (parte.Caras.Count == 0) return 1f;

            var centro = parte.CalcularCentro();
            float max = 0;

            foreach (var cara in parte.Caras.Values)
                foreach (var v in cara.Vertices.Values)
                    max = Math.Max(max, Distancia3D(v, centro));

            return Math.Max(max * 1.5f, 1f);
        }

        // Distancia 3D (X, Y, Z)
        private float Distancia3D(Vertice a, Vertice b)
        {
            float dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z;
            return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        // Selecciona una parte encontrada
        private void SeleccionarParte(Parte parte, string nombre)
        {
            parteSeleccionada = parte;
            nombreParteSeleccionada = nombre;
            movimientosParte.EstablecerObjeto(parte);
        }

        // Procesa los movimientos de teclado sobre la parte seleccionada
        public void ProcesarMovimientos(KeyboardState teclado)
        {
            if (parteSeleccionada != null)
                movimientosParte.ProcesarTeclado(teclado);
        }

        // Propiedades de lectura
        public bool HayParteSeleccionada => parteSeleccionada != null;
        public string NombreParteSeleccionada => nombreParteSeleccionada;

        // Limpia selección
        public void LimpiarSeleccion()
        {
            parteSeleccionada = null;
            nombreParteSeleccionada = "Ninguna";
        }
    }
}
