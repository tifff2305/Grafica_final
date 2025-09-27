using System;
using System.Collections.Generic;
using OpenTK.Input;
using GraficaFinal.Modelos;

namespace GraficaFinal.Utilidades
{
    public class SelectorPartes
    {
        private Parte? parteSeleccionada;
        private Movimientos movimientosParte = new Movimientos();
        private string nombreParteSeleccionada = "Ninguna";

        public bool ProcesarClick(float mouseX, float mouseY, int windowWidth, int windowHeight, Escenario escenario)
        {

            Console.WriteLine($"Click en: Mouse({mouseX}, {mouseY}) Ventana({windowWidth}x{windowHeight})");

            // Convertir coordenadas de mouse a coordenadas del mundo
            var puntoClick = ConvertirMouseAMundo(mouseX, mouseY, windowWidth, windowHeight);
            Console.WriteLine($"Punto 3D: ({puntoClick.X:F2}, {puntoClick.Y:F2}, {puntoClick.Z:F2})");

            // Variables para encontrar la parte más cercana
            Parte parteEncontrada = null;
            string nombreParteEncontrada = "";
            float distanciaMinima = float.MaxValue;

            // Buscar en todos los objetos del escenario
            foreach (var (nombreObjeto, objeto) in escenario.Objetos)
            {
                Console.WriteLine($"Revisando objeto: {nombreObjeto}");

                foreach (var (nombreParte, parte) in objeto.Partes)
                {
                    var centroParte = parte.CalcularCentro();
                    float radio = CalcularRadioParte(parte);

                    // Calcular distancia
                    float dx = puntoClick.X - centroParte.X;
                    float dy = puntoClick.Y - centroParte.Y;
                    float distancia = (float)Math.Sqrt(dx * dx + dy * dy);

                    Console.WriteLine($"  Parte: {nombreParte} - Centro({centroParte.X:F2}, {centroParte.Y:F2}, {centroParte.Z:F2}) Radio: {radio:F2}");
                    Console.WriteLine($"    Distancia: {distancia:F2} vs Radio: {radio:F2}");

                    // Si está dentro del radio Y es más cercana que la anterior
                    if (distancia <= radio && distancia < distanciaMinima)
                    {
                        parteEncontrada = parte;
                        nombreParteEncontrada = nombreParte;
                        distanciaMinima = distancia;
                        Console.WriteLine($"    ¡Nueva candidata más cercana! {nombreParte} (distancia: {distancia:F2})");
                    }
                }
            }

            // Si se encontró alguna parte
            if (parteEncontrada != null)
            {
                Console.WriteLine($"¡PARTE SELECCIONADA! {nombreParteEncontrada} (distancia final: {distanciaMinima:F2})");
                SeleccionarParte(parteEncontrada, nombreParteEncontrada);
                return true;
            }

            Console.WriteLine("No se encontró ninguna parte");
            LimpiarSeleccion();
            return false;
        }

        private Vertice ConvertirMouseAMundo(float mouseX, float mouseY, int windowWidth, int windowHeight)
        {
            float x = (mouseX / windowWidth - 0.5f) * 20;
            float y = (0.5f - mouseY / windowHeight) * 15;
            float z = 0;

            return new Vertice(x, y, z);
        }

        private bool EsClickEnParte(Vertice puntoClick, Parte parte)
        {
            var centroParte = parte.CalcularCentro();
            float radioAproximado = CalcularRadioParte(parte);

            float dx = puntoClick.X - centroParte.X;
            float dy = puntoClick.Y - centroParte.Y;
            float distancia = (float)Math.Sqrt(dx * dx + dy * dy);

            Console.WriteLine($"    Distancia: {distancia:F2} vs Radio: {radioAproximado:F2}");

            return distancia <= radioAproximado;
        }

        private float CalcularRadioParte(Parte parte)
        {
            if (parte.Caras.Count == 0) return 1.0f;

            var centroParte = parte.CalcularCentro();
            float maxDistancia = 0f;

            foreach (var cara in parte.Caras.Values)
            {
                foreach (var vertice in cara.Vertices.Values)
                {
                    float dx = vertice.X - centroParte.X;
                    float dy = vertice.Y - centroParte.Y;
                    float dz = vertice.Z - centroParte.Z;
                    float distancia = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);

                    if (distancia > maxDistancia)
                        maxDistancia = distancia;
                }
            }

            return Math.Max(maxDistancia * 1.5f, 1.0f);
        }

        private void SeleccionarParte(Parte parte, string nombre)
        {
            parteSeleccionada = parte;
            nombreParteSeleccionada = nombre;
            movimientosParte.EstablecerObjeto(parte);
        }

        public void ProcesarMovimientos(KeyboardState teclado)
        {
            if (parteSeleccionada != null)
            {
                movimientosParte.ProcesarTeclado(teclado);
            }
        }

        public bool HayParteSeleccionada => parteSeleccionada != null;
        public string NombreParteSeleccionada => nombreParteSeleccionada;

        public void LimpiarSeleccion()
        {
            parteSeleccionada = null;
            nombreParteSeleccionada = "Ninguna";
        }
    }
}