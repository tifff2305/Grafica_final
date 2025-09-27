using OpenTK.Graphics;

namespace GraficaFinal.Modelos
{
    public class Compu : Objeto
    {
        public Compu() : base()
        {
            this.DefinirEstructura();
        }

        public Compu(float coordX = 0, float coordY = 0, float coordZ = 0) : base()
        {
            this.Trasladar(new Vertice(coordX, coordY, coordZ));
            this.DefinirEstructura();
        }

        private void DefinirEstructura()
        {
            // Construir las partes con ubicaciones relativas al centro del objeto
            this.GenerarMonitor();
            this.GenerarCPU();
            this.GenerarTeclado();
        }

        private void GenerarMonitor()
        {
            // Ubicación relativa: centrado y hacia atrás
            var seccionMonitor = new Parte();

            // Medidas del monitor
            float anchuraMonitor = 1.4f;
            float alturaMonitor = 0.8f;
            float grosorMonitor = 0.1f;

            // Colores
            float rojoGris = 0.5f, verdeGris = 0.5f, azulGris = 0.5f;        // Marco gris
            float rojoBanco = 0.9f, verdeBanco = 0.9f, azulBanco = 0.9f;      // Pantalla blanca

            // Puntos relativos a la sección
            var puntosVertices = new Vertice[]
            {
                // Marco frontal - GRIS (bordes exteriores)
                new Vertice(-anchuraMonitor, -alturaMonitor, grosorMonitor),     // 0
                new Vertice( anchuraMonitor, -alturaMonitor, grosorMonitor),     // 1
                new Vertice( anchuraMonitor,  alturaMonitor, grosorMonitor),     // 2
                new Vertice(-anchuraMonitor,  alturaMonitor, grosorMonitor),     // 3

                // Pantalla interior - BLANCA
                new Vertice(-anchuraMonitor * 0.85f, -alturaMonitor * 0.85f, grosorMonitor + 0.01f), // 4
                new Vertice( anchuraMonitor * 0.85f, -alturaMonitor * 0.85f, grosorMonitor + 0.01f), // 5
                new Vertice( anchuraMonitor * 0.85f,  alturaMonitor * 0.85f, grosorMonitor + 0.01f), // 6
                new Vertice(-anchuraMonitor * 0.85f,  alturaMonitor * 0.85f, grosorMonitor + 0.01f), // 7

                // Cara derecha - GRIS
                new Vertice( anchuraMonitor, -alturaMonitor,  grosorMonitor),    // 8
                new Vertice( anchuraMonitor, -alturaMonitor, -grosorMonitor),    // 9
                new Vertice( anchuraMonitor,  alturaMonitor, -grosorMonitor),    // 10
                new Vertice( anchuraMonitor,  alturaMonitor,  grosorMonitor),    // 11

                // Cara trasera - GRIS
                new Vertice( anchuraMonitor, -alturaMonitor, -grosorMonitor),    // 12
                new Vertice(-anchuraMonitor, -alturaMonitor, -grosorMonitor),    // 13
                new Vertice(-anchuraMonitor,  alturaMonitor, -grosorMonitor),    // 14
                new Vertice( anchuraMonitor,  alturaMonitor, -grosorMonitor),    // 15

                // Cara izquierda - GRIS
                new Vertice(-anchuraMonitor, -alturaMonitor, -grosorMonitor),    // 16
                new Vertice(-anchuraMonitor, -alturaMonitor,  grosorMonitor),    // 17
                new Vertice(-anchuraMonitor,  alturaMonitor,  grosorMonitor),    // 18
                new Vertice(-anchuraMonitor,  alturaMonitor, -grosorMonitor),    // 19

                // Cara superior - GRIS
                new Vertice(-anchuraMonitor,  alturaMonitor,  grosorMonitor),    // 20
                new Vertice( anchuraMonitor,  alturaMonitor,  grosorMonitor),    // 21
                new Vertice( anchuraMonitor,  alturaMonitor, -grosorMonitor),    // 22
                new Vertice(-anchuraMonitor,  alturaMonitor, -grosorMonitor),    // 23

                // Cara inferior - GRIS
                new Vertice(-anchuraMonitor, -alturaMonitor, -grosorMonitor),    // 24
                new Vertice( anchuraMonitor, -alturaMonitor, -grosorMonitor),    // 25
                new Vertice( anchuraMonitor, -alturaMonitor,  grosorMonitor),    // 26
                new Vertice(-anchuraMonitor, -alturaMonitor,  grosorMonitor),    // 27
            };

            // Aplicar posición relativa (centrado y hacia atrás)
            var desplazamientoMonitor = new Vertice(0f, 0.3f, -1.2f);
            foreach (var punto in puntosVertices)
            {
                punto.X += desplazamientoMonitor.X;
                punto.Y += desplazamientoMonitor.Y;
                punto.Z += desplazamientoMonitor.Z;
            }

            // Marco frontal (gris)
            var marcoFrontalMonitor = new Cara();
            foreach (var punto in puntosVertices)
            {
                marcoFrontalMonitor.AddVertice($"v{System.Array.IndexOf(puntosVertices, punto)}", punto);
            }
            marcoFrontalMonitor.Color = new Color4(rojoGris, verdeGris, azulGris, 1.0f);
            seccionMonitor.AddCara("MarcoFrontal", marcoFrontalMonitor);

            // Pantalla interior (blanca)
            var pantallaInterior = new Cara();
            for (int i = 4; i <= 7; i++)
            {
                pantallaInterior.AddVertice($"pantalla{i}", puntosVertices[i]);
            }
            pantallaInterior.Color = new Color4(rojoBanco, verdeBanco, azulBanco, 1.0f);
            seccionMonitor.AddCara("Pantalla", pantallaInterior);

            // Caras laterales del monitor
            this.CrearCarasLateralesMonitor(seccionMonitor, puntosVertices, "Monitor", 8, rojoGris, verdeGris, azulGris);

            this.AddParte("Monitor", seccionMonitor);
        }

        private void GenerarCPU()
        {
            // Ubicación relativa: a la derecha del centro
            var seccionCPU = new Parte();

            // Medidas del CPU
            float anchuraCPU = 0.4f;
            float alturaCPU = 1.2f;
            float grosorCPU = 0.5f;

            // Color gris
            float rojoGris = 0.5f, verdeGris = 0.5f, azulGris = 0.5f;

            // Puntos relativos a la sección
            var puntosVertices = new Vertice[]
            {
                // Cara frontal
                new Vertice(-anchuraCPU, -alturaCPU,  grosorCPU),    // 0
                new Vertice( anchuraCPU, -alturaCPU,  grosorCPU),    // 1
                new Vertice( anchuraCPU,  alturaCPU,  grosorCPU),    // 2
                new Vertice(-anchuraCPU,  alturaCPU,  grosorCPU),    // 3

                // Cara derecha
                new Vertice( anchuraCPU, -alturaCPU,  grosorCPU),    // 4
                new Vertice( anchuraCPU, -alturaCPU, -grosorCPU),    // 5
                new Vertice( anchuraCPU,  alturaCPU, -grosorCPU),    // 6
                new Vertice( anchuraCPU,  alturaCPU,  grosorCPU),    // 7

                // Cara trasera
                new Vertice( anchuraCPU, -alturaCPU, -grosorCPU),    // 8
                new Vertice(-anchuraCPU, -alturaCPU, -grosorCPU),    // 9
                new Vertice(-anchuraCPU,  alturaCPU, -grosorCPU),    // 10
                new Vertice( anchuraCPU,  alturaCPU, -grosorCPU),    // 11

                // Cara izquierda
                new Vertice(-anchuraCPU, -alturaCPU, -grosorCPU),    // 12
                new Vertice(-anchuraCPU, -alturaCPU,  grosorCPU),    // 13
                new Vertice(-anchuraCPU,  alturaCPU,  grosorCPU),    // 14
                new Vertice(-anchuraCPU,  alturaCPU, -grosorCPU),    // 15

                // Cara superior
                new Vertice(-anchuraCPU,  alturaCPU,  grosorCPU),    // 16
                new Vertice( anchuraCPU,  alturaCPU,  grosorCPU),    // 17
                new Vertice( anchuraCPU,  alturaCPU, -grosorCPU),    // 18
                new Vertice(-anchuraCPU,  alturaCPU, -grosorCPU),    // 19

                // Cara inferior
                new Vertice(-anchuraCPU, -alturaCPU, -grosorCPU),    // 20
                new Vertice( anchuraCPU, -alturaCPU, -grosorCPU),    // 21
                new Vertice( anchuraCPU, -alturaCPU,  grosorCPU),    // 22
                new Vertice(-anchuraCPU, -alturaCPU,  grosorCPU),    // 23
            };

            // Aplicar posición relativa (a la derecha del centro)
            var desplazamientoCPU = new Vertice(2.0f, 0.5f, -0.5f);
            foreach (var punto in puntosVertices)
            {
                punto.X += desplazamientoCPU.X;
                punto.Y += desplazamientoCPU.Y;
                punto.Z += desplazamientoCPU.Z;
            }

            this.CrearCarasCompletasSeccion(seccionCPU, puntosVertices, "CPU", rojoGris, verdeGris, azulGris);
            this.AddParte("CPU", seccionCPU);
        }

        private void GenerarTeclado()
        {
            // Ubicación relativa: adelante y abajo
            var seccionTeclado = new Parte();

            // Medidas del teclado
            float anchuraTeclado = 1.0f;
            float alturaTeclado = 0.05f; // Muy delgado
            float grosorTeclado = 0.3f;

            // Color gris oscuro
            float rojoOscuro = 0.3f, verdeOscuro = 0.3f, azulOscuro = 0.3f;

            // Puntos relativos a la sección
            var puntosVertices = new Vertice[]
            {
                // Cara frontal
                new Vertice(-anchuraTeclado, -alturaTeclado,  grosorTeclado),    // 0
                new Vertice( anchuraTeclado, -alturaTeclado,  grosorTeclado),    // 1
                new Vertice( anchuraTeclado,  alturaTeclado,  grosorTeclado),    // 2
                new Vertice(-anchuraTeclado,  alturaTeclado,  grosorTeclado),    // 3

                // Cara derecha
                new Vertice( anchuraTeclado, -alturaTeclado,  grosorTeclado),    // 4
                new Vertice( anchuraTeclado, -alturaTeclado, -grosorTeclado),    // 5
                new Vertice( anchuraTeclado,  alturaTeclado, -grosorTeclado),    // 6
                new Vertice( anchuraTeclado,  alturaTeclado,  grosorTeclado),    // 7

                // Cara trasera
                new Vertice( anchuraTeclado, -alturaTeclado, -grosorTeclado),    // 8
                new Vertice(-anchuraTeclado, -alturaTeclado, -grosorTeclado),    // 9
                new Vertice(-anchuraTeclado,  alturaTeclado, -grosorTeclado),    // 10
                new Vertice( anchuraTeclado,  alturaTeclado, -grosorTeclado),    // 11

                // Cara izquierda
                new Vertice(-anchuraTeclado, -alturaTeclado, -grosorTeclado),    // 12
                new Vertice(-anchuraTeclado, -alturaTeclado,  grosorTeclado),    // 13
                new Vertice(-anchuraTeclado,  alturaTeclado,  grosorTeclado),    // 14
                new Vertice(-anchuraTeclado,  alturaTeclado, -grosorTeclado),    // 15

                // Cara superior (la más visible)
                new Vertice(-anchuraTeclado,  alturaTeclado,  grosorTeclado),    // 16
                new Vertice( anchuraTeclado,  alturaTeclado,  grosorTeclado),    // 17
                new Vertice( anchuraTeclado,  alturaTeclado, -grosorTeclado),    // 18
                new Vertice(-anchuraTeclado,  alturaTeclado, -grosorTeclado),    // 19

                // Cara inferior
                new Vertice(-anchuraTeclado, -alturaTeclado, -grosorTeclado),    // 20
                new Vertice( anchuraTeclado, -alturaTeclado, -grosorTeclado),    // 21
                new Vertice( anchuraTeclado, -alturaTeclado,  grosorTeclado),    // 22
                new Vertice(-anchuraTeclado, -alturaTeclado,  grosorTeclado),    // 23
            };

            // Aplicar posición relativa (adelante y abajo)
            var desplazamientoTeclado = new Vertice(0f, -0.8f, -0.5f);
            foreach (var punto in puntosVertices)
            {
                punto.X += desplazamientoTeclado.X;
                punto.Y += desplazamientoTeclado.Y;
                punto.Z += desplazamientoTeclado.Z;
            }

            this.CrearCarasCompletasSeccion(seccionTeclado, puntosVertices, "Teclado", rojoOscuro, verdeOscuro, azulOscuro);
            this.AddParte("Teclado", seccionTeclado);
        }

        private void CrearCarasCompletasSeccion(Parte seccionParte, Vertice[] puntosVertices, string prefijoNombre, float rojo, float verde, float azul)
        {
            var colorComponente = new Color4(rojo, verde, azul, 1.0f);

            // Cara frontal
            var superficieFrontal = new Cara();
            for (int i = 0; i <= 3; i++)
            {
                superficieFrontal.AddVertice($"frontal{i}", puntosVertices[i]);
            }
            superficieFrontal.Color = colorComponente;
            seccionParte.AddCara("CaraFrontal", superficieFrontal);

            // Cara trasera
            var superficieTrasera = new Cara();
            for (int i = 8; i <= 11; i++)
            {
                superficieTrasera.AddVertice($"trasera{i}", puntosVertices[i]);
            }
            superficieTrasera.Color = new Color4(rojo * 0.8f, verde * 0.8f, azul * 0.8f, 1.0f);
            seccionParte.AddCara("CaraTrasera", superficieTrasera);

            // Cara derecha
            var superficieDerecha = new Cara();
            for (int i = 4; i <= 7; i++)
            {
                superficieDerecha.AddVertice($"derecha{i}", puntosVertices[i]);
            }
            superficieDerecha.Color = new Color4(rojo * 0.6f, verde * 0.6f, azul * 0.6f, 1.0f);
            seccionParte.AddCara("CaraDerecha", superficieDerecha);

            // Cara izquierda
            var superficieIzquierda = new Cara();
            for (int i = 12; i <= 15; i++)
            {
                superficieIzquierda.AddVertice($"izquierda{i}", puntosVertices[i]);
            }
            superficieIzquierda.Color = new Color4(rojo * 0.5f, verde * 0.5f, azul * 0.5f, 1.0f);
            seccionParte.AddCara("CaraIzquierda", superficieIzquierda);

            // Cara superior
            var superficieSuperior = new Cara();
            for (int i = 16; i <= 19; i++)
            {
                superficieSuperior.AddVertice($"superior{i}", puntosVertices[i]);
            }
            superficieSuperior.Color = new Color4(rojo * 0.7f, verde * 0.7f, azul * 0.7f, 1.0f);
            seccionParte.AddCara("CaraSuperior", superficieSuperior);

            // Cara inferior
            var superficieInferior = new Cara();
            for (int i = 20; i <= 23; i++)
            {
                superficieInferior.AddVertice($"inferior{i}", puntosVertices[i]);
            }
            superficieInferior.Color = new Color4(rojo * 0.9f, verde * 0.9f, azul * 0.9f, 1.0f);
            seccionParte.AddCara("CaraInferior", superficieInferior);
        }

        private void CrearCarasLateralesMonitor(Parte seccionParte, Vertice[] puntosVertices, string prefijoNombre, int indiceInicio, float rojo, float verde, float azul)
        {
            var colorBase = new Color4(rojo, verde, azul, 1.0f);

            // Cara derecha
            var superficieDerecha = new Cara();
            for (int i = indiceInicio; i <= indiceInicio + 3; i++)
            {
                superficieDerecha.AddVertice($"derecha{i}", puntosVertices[i]);
            }
            superficieDerecha.Color = new Color4(rojo * 0.6f, verde * 0.6f, azul * 0.6f, 1.0f);
            seccionParte.AddCara("CaraDerecha", superficieDerecha);

            // Cara trasera
            var superficieTrasera = new Cara();
            for (int i = indiceInicio + 4; i <= indiceInicio + 7; i++)
            {
                superficieTrasera.AddVertice($"trasera{i}", puntosVertices[i]);
            }
            superficieTrasera.Color = new Color4(rojo * 0.8f, verde * 0.8f, azul * 0.8f, 1.0f);
            seccionParte.AddCara("CaraTrasera", superficieTrasera);

            // Cara izquierda
            var superficieIzquierda = new Cara();
            for (int i = indiceInicio + 8; i <= indiceInicio + 11; i++)
            {
                superficieIzquierda.AddVertice($"izquierda{i}", puntosVertices[i]);
            }
            superficieIzquierda.Color = new Color4(rojo * 0.5f, verde * 0.5f, azul * 0.5f, 1.0f);
            seccionParte.AddCara("CaraIzquierda", superficieIzquierda);

            // Cara superior
            var superficieSuperior = new Cara();
            for (int i = indiceInicio + 12; i <= indiceInicio + 15; i++)
            {
                superficieSuperior.AddVertice($"superior{i}", puntosVertices[i]);
            }
            superficieSuperior.Color = new Color4(rojo * 0.7f, verde * 0.7f, azul * 0.7f, 1.0f);
            seccionParte.AddCara("CaraSuperior", superficieSuperior);

            // Cara inferior
            var superficieInferior = new Cara();
            for (int i = indiceInicio + 16; i <= indiceInicio + 19; i++)
            {
                superficieInferior.AddVertice($"inferior{i}", puntosVertices[i]);
            }
            superficieInferior.Color = new Color4(rojo * 0.9f, verde * 0.9f, azul * 0.9f, 1.0f);
            seccionParte.AddCara("CaraInferior", superficieInferior);
        }
    }
}