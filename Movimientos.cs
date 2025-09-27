using OpenTK.Input;
using GraficaFinal.Modelos;

namespace GraficaFinal.Utilidades
{
    public class Movimientos
    {
        private Interface objetoActivo;
        private float velocidadMovimiento = 0.1f;
        private float velocidadRotacion = 3.0f;
        private float factorEscala = 0.02f;

        public void EstablecerObjeto(Interface objeto)
        {
            objetoActivo = objeto;
        }

        public void ProcesarTeclado(KeyboardState teclado)
        {
            if (objetoActivo == null) return;

            ProcesarMovimiento(teclado);
            ProcesarRotacion(teclado);
            ProcesarEscalado(teclado);
            ProcesarReflexion(teclado);
        }

        //Trasladar
        private void ProcesarMovimiento(KeyboardState teclado)
        {
            if (teclado.IsKeyDown(Key.W))
                objetoActivo.Trasladar(new Vertice(0, 0, velocidadMovimiento));

            if (teclado.IsKeyDown(Key.S))
                objetoActivo.Trasladar(new Vertice(0, 0, -velocidadMovimiento));

            if (teclado.IsKeyDown(Key.A))
                objetoActivo.Trasladar(new Vertice(-velocidadMovimiento, 0, 0));

            if (teclado.IsKeyDown(Key.D))
                objetoActivo.Trasladar(new Vertice(velocidadMovimiento, 0, 0));

            if (teclado.IsKeyDown(Key.Q))
                objetoActivo.Trasladar(new Vertice(0, velocidadMovimiento, 0));

            if (teclado.IsKeyDown(Key.E))
                objetoActivo.Trasladar(new Vertice(0, -velocidadMovimiento, 0));
        }

        //Rotar
        private void ProcesarRotacion(KeyboardState teclado)
        {
            var centroObjeto = objetoActivo.CalcularCentro();

            if (teclado.IsKeyDown(Key.Left))
                objetoActivo.Rotar(new Vertice(0, -velocidadRotacion, 0), centroObjeto);

            if (teclado.IsKeyDown(Key.Right))
                objetoActivo.Rotar(new Vertice(0, velocidadRotacion, 0), centroObjeto);

            if (teclado.IsKeyDown(Key.Up))
                objetoActivo.Rotar(new Vertice(-velocidadRotacion, 0, 0), centroObjeto);

            if (teclado.IsKeyDown(Key.Down))
                objetoActivo.Rotar(new Vertice(velocidadRotacion, 0, 0), centroObjeto);
        }

        //Escalar
        private void ProcesarEscalado(KeyboardState teclado)
        {
            if (teclado.IsKeyDown(Key.Plus) || teclado.IsKeyDown(Key.KeypadPlus))
                objetoActivo.Escalar(new Vertice(1 + factorEscala, 1 + factorEscala, 1 + factorEscala));

            if (teclado.IsKeyDown(Key.Minus) || teclado.IsKeyDown(Key.KeypadMinus))
                objetoActivo.Escalar(new Vertice(1 - factorEscala, 1 - factorEscala, 1 - factorEscala));
        }

        //Reflejar
        private void ProcesarReflexion(KeyboardState teclado)
        {
            if (teclado.IsKeyDown(Key.H))
                objetoActivo.Reflejar(new Vertice(1, 0, 0)); // X

            if (teclado.IsKeyDown(Key.J))
                objetoActivo.Reflejar(new Vertice(0, 1, 0)); // Y

            if (teclado.IsKeyDown(Key.K))
                objetoActivo.Reflejar(new Vertice(0, 0, 1)); // Z
        }

        public void CambiarVelocidades(float movimiento, float rotacion, float escala)
        {
            velocidadMovimiento = movimiento;
            velocidadRotacion = rotacion;
            factorEscala = escala;
        }
    }
}