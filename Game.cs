using System;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using GraficaFinal.Modelos;
using GraficaFinal.Utilidades;
//using GraficaFinal.Objetos;
namespace GraficaFinal
{
    class Game : GameWindow
    {
        private Escenario escenario = new Escenario();
        private Movimientos movimientos = new Movimientos();
        private Dictionary<int, Objeto> objetosDisponibles = new Dictionary<int, Objeto>();
        private Objeto? objetoSeleccionado;
        private SelectorPartes selectorPartes = new SelectorPartes();
        private bool modoSeleccionPartes = false;
        private int objetoActivo = 1;

        public Game(int width, int height, string title) : base(width, height, GraphicsMode.Default, title)
        {
        }

        protected override void OnLoad(EventArgs e)
        {
            GL.ClearColor(0.2f, 0.5f, 0.7f, 0.0f);
            GL.Enable(EnableCap.DepthTest);

            escenario = new Escenario();

            // Una sola línea que carga si existe o crea si no existe
            var objeto1 = Serializador.CargarOCrear<Compu>("objeto1");
            objeto1.Trasladar(new Vertice(-3, 0, 0));
            escenario.AddObjeto("obj1", objeto1);
            objetosDisponibles.Add(1, objeto1);

            var objeto2 = Serializador.CargarOCrear<U>("objeto2");
            objeto2.Trasladar(new Vertice(3, 0, -2));
            escenario.AddObjeto("obj2", objeto2);
            objetosDisponibles.Add(2, objeto2);

            base.OnLoad(e);
        }

        // Renderizado: dibuja en pantalla cada frame
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            var perspective = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, Width / (float)Height, 0.1f, 100.0f);
            GL.LoadMatrix(ref perspective);

            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
            GL.Translate(0.0, 0.0, -8.0);

            escenario.Dibujar();

            SwapBuffers();
            base.OnRenderFrame(e);
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            if (e.Button == MouseButton.Left && modoSeleccionPartes)
            {
                // Búsqueda automática en todo el escenario
                bool parteSeleccionada = selectorPartes.ProcesarClick(e.X, e.Y, Width, Height, escenario);
                
                if (parteSeleccionada)
                {
                    Title = $"Parte seleccionada: {selectorPartes.NombreParteSeleccionada}";
                }
                else
                {
                    Title = "Click en vacío - Ninguna parte seleccionada";
                }
            }
            base.OnMouseDown(e);
        }


        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            KeyboardState teclado = Keyboard.GetState();

            if (teclado.IsKeyDown(Key.Tab))
            {
                modoSeleccionPartes = !modoSeleccionPartes;
                selectorPartes.LimpiarSeleccion();
                Title = modoSeleccionPartes ? "MODO PARTES - Click para seleccionar" : "MODO OBJETO";
                Console.WriteLine($"Modo cambiado a: {(modoSeleccionPartes ? "PARTES" : "OBJETO")}");
                
                // Esperar a que se suelte la tecla para evitar cambios rápidos
                while (Keyboard.GetState().IsKeyDown(Key.Tab))
                {
                    System.Threading.Thread.Sleep(10);
                }
            }

            if (modoSeleccionPartes)
            {
                selectorPartes.ProcesarMovimientos(teclado);
            }
            else
            {

                ProcesarSeleccionGenerica(teclado);
                if (objetoSeleccionado != null)
                {
                    movimientos.ProcesarTeclado(teclado);
                }
            }

            base.OnUpdateFrame(e);
        }

        // Redimensionado: ajusta viewport cuando cambia el tamaño de ventana
        protected override void OnResize(EventArgs e)
        {
            GL.Viewport(0, 0, Width, Height);
            base.OnResize(e);
        }
        
        private void ProcesarSeleccionGenerica(KeyboardState teclado)
        {
            // Detectar automáticamente cuántos objetos hay y habilitar esas teclas
            for (int numero = 1; numero <= objetosDisponibles.Count; numero++)
            {
                Key teclaNumero = (Key)((int)Key.Number1 + numero - 1);
                
                if (teclado.IsKeyDown(teclaNumero))
                {
                    objetoActivo = numero;
                    objetoSeleccionado = objetosDisponibles[objetoActivo];
                    movimientos.EstablecerObjeto(objetoSeleccionado);
                    Title = $"Objeto {objetoActivo} seleccionado";
                    break;
                }
            }
        }
    }
}