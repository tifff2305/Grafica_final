using OpenTK.Graphics;

namespace GraficaFinal.Modelos
{
    public class U : Objeto
    {

        public U() : base()
        {
            this.ConstruirLetraU();
        }
        
        public U(float coordX = 0, float coordY = 0, float coordZ = 0) : base()
        {
            this.Trasladar(new Vertice(coordX, coordY, coordZ));
            this.ConstruirLetraU();
        }

        private void ConstruirLetraU()
        {
            // Construir las tres partes de la letra U
            this.CrearPilarIzquierdo();
            this.CrearPilarDerecho();
            this.CrearBaseConectora();
        }

        private void CrearPilarIzquierdo()
        {
            var parteIzquierda = new Parte();

            // Dimensiones del pilar izquierdo
            float anchoColumna = 0.4f;
            float altoColumna = 1.8f;
            float profundoColumna = 0.4f;

            float rojoAzul = 0.5f, verdeAzul = 0.1f, azulAzul = 0.8f;

            var verticesColumna = new Vertice[]
            {
                // Cara frontal
                new Vertice(-anchoColumna, -altoColumna, profundoColumna),    // 0
                new Vertice( anchoColumna, -altoColumna, profundoColumna),    // 1
                new Vertice( anchoColumna,  altoColumna, profundoColumna),    // 2
                new Vertice(-anchoColumna,  altoColumna, profundoColumna),    // 3

                // Cara derecha
                new Vertice( anchoColumna, -altoColumna, profundoColumna),    // 4
                new Vertice( anchoColumna, -altoColumna, -profundoColumna),   // 5
                new Vertice( anchoColumna,  altoColumna, -profundoColumna),   // 6
                new Vertice( anchoColumna,  altoColumna, profundoColumna),    // 7

                // Cara trasera
                new Vertice( anchoColumna, -altoColumna, -profundoColumna),   // 8
                new Vertice(-anchoColumna, -altoColumna, -profundoColumna),   // 9
                new Vertice(-anchoColumna,  altoColumna, -profundoColumna),   // 10
                new Vertice( anchoColumna,  altoColumna, -profundoColumna),   // 11

                // Cara izquierda
                new Vertice(-anchoColumna, -altoColumna, -profundoColumna),   // 12
                new Vertice(-anchoColumna, -altoColumna, profundoColumna),    // 13
                new Vertice(-anchoColumna,  altoColumna, profundoColumna),    // 14
                new Vertice(-anchoColumna,  altoColumna, -profundoColumna),   // 15

                // Cara superior
                new Vertice(-anchoColumna,  altoColumna, profundoColumna),    // 16
                new Vertice( anchoColumna,  altoColumna, profundoColumna),    // 17
                new Vertice( anchoColumna,  altoColumna, -profundoColumna),   // 18
                new Vertice(-anchoColumna,  altoColumna, -profundoColumna),   // 19

                // Cara inferior
                new Vertice(-anchoColumna, -altoColumna, -profundoColumna),   // 20
                new Vertice( anchoColumna, -altoColumna, -profundoColumna),   // 21
                new Vertice( anchoColumna, -altoColumna, profundoColumna),    // 22
                new Vertice(-anchoColumna, -altoColumna, profundoColumna),    // 23
            };

            // Posición relativa del pilar izquierdo
            var ubicacionIzquierda = new Vertice(-1.2f, 0.2f, 0f);
            foreach (var vertice in verticesColumna)
            {
                vertice.X += ubicacionIzquierda.X;
                vertice.Y += ubicacionIzquierda.Y;
                vertice.Z += ubicacionIzquierda.Z;
            }

            this.GenerarCarasCompletas(parteIzquierda, verticesColumna, "PilarIzq", rojoAzul, verdeAzul, azulAzul);
            this.AddParte("PilarIzquierdo", parteIzquierda);
        }

        private void CrearPilarDerecho()
        {
            var parteDerecha = new Parte();

            // Dimensiones del pilar derecho
            float anchoColumna = 0.4f;
            float altoColumna = 1.8f;
            float profundoColumna = 0.4f;

            // Color rojo
            float rojoRojo = 0.8f, verdeRojo = 0.2f, azulRojo = 0.2f;

            var verticesColumna = new Vertice[]
            {
                // Cara frontal
                new Vertice(-anchoColumna, -altoColumna, profundoColumna),    // 0
                new Vertice( anchoColumna, -altoColumna, profundoColumna),    // 1
                new Vertice( anchoColumna,  altoColumna, profundoColumna),    // 2
                new Vertice(-anchoColumna,  altoColumna, profundoColumna),    // 3

                // Cara derecha
                new Vertice( anchoColumna, -altoColumna, profundoColumna),    // 4
                new Vertice( anchoColumna, -altoColumna, -profundoColumna),   // 5
                new Vertice( anchoColumna,  altoColumna, -profundoColumna),   // 6
                new Vertice( anchoColumna,  altoColumna, profundoColumna),    // 7

                // Cara trasera
                new Vertice( anchoColumna, -altoColumna, -profundoColumna),   // 8
                new Vertice(-anchoColumna, -altoColumna, -profundoColumna),   // 9
                new Vertice(-anchoColumna,  altoColumna, -profundoColumna),   // 10
                new Vertice( anchoColumna,  altoColumna, -profundoColumna),   // 11

                // Cara izquierda
                new Vertice(-anchoColumna, -altoColumna, -profundoColumna),   // 12
                new Vertice(-anchoColumna, -altoColumna, profundoColumna),    // 13
                new Vertice(-anchoColumna,  altoColumna, profundoColumna),    // 14
                new Vertice(-anchoColumna,  altoColumna, -profundoColumna),   // 15

                // Cara superior
                new Vertice(-anchoColumna,  altoColumna, profundoColumna),    // 16
                new Vertice( anchoColumna,  altoColumna, profundoColumna),    // 17
                new Vertice( anchoColumna,  altoColumna, -profundoColumna),   // 18
                new Vertice(-anchoColumna,  altoColumna, -profundoColumna),   // 19

                // Cara inferior
                new Vertice(-anchoColumna, -altoColumna, -profundoColumna),   // 20
                new Vertice( anchoColumna, -altoColumna, -profundoColumna),   // 21
                new Vertice( anchoColumna, -altoColumna, profundoColumna),    // 22
                new Vertice(-anchoColumna, -altoColumna, profundoColumna),    // 23
            };

            // Posición relativa del pilar derecho
            var ubicacionDerecha = new Vertice(1.2f, 0.2f, 0f);
            foreach (var vertice in verticesColumna)
            {
                vertice.X += ubicacionDerecha.X;
                vertice.Y += ubicacionDerecha.Y;
                vertice.Z += ubicacionDerecha.Z;
            }

            this.GenerarCarasCompletas(parteDerecha, verticesColumna, "PilarDer", rojoRojo, verdeRojo, azulRojo);
            this.AddParte("PilarDerecho", parteDerecha);
        }

        private void CrearBaseConectora()
        {
            var parteBase = new Parte();

            // Dimensiones de la base horizontal
            float anchoBase = 2.8f;
            float altoBase = 0.4f;
            float profundoBase = 0.4f;

            // Color verde
            float rojoVerde = 0.2f, verdeVerde = 0.8f, azulVerde = 0.3f;

            var verticesBase = new Vertice[]
            {
                // Cara frontal
                new Vertice(-anchoBase, -altoBase, profundoBase),    // 0
                new Vertice( anchoBase, -altoBase, profundoBase),    // 1
                new Vertice( anchoBase,  altoBase, profundoBase),    // 2
                new Vertice(-anchoBase,  altoBase, profundoBase),    // 3

                // Cara derecha
                new Vertice( anchoBase, -altoBase, profundoBase),    // 4
                new Vertice( anchoBase, -altoBase, -profundoBase),   // 5
                new Vertice( anchoBase,  altoBase, -profundoBase),   // 6
                new Vertice( anchoBase,  altoBase, profundoBase),    // 7

                // Cara trasera
                new Vertice( anchoBase, -altoBase, -profundoBase),   // 8
                new Vertice(-anchoBase, -altoBase, -profundoBase),   // 9
                new Vertice(-anchoBase,  altoBase, -profundoBase),   // 10
                new Vertice( anchoBase,  altoBase, -profundoBase),   // 11

                // Cara izquierda
                new Vertice(-anchoBase, -altoBase, -profundoBase),   // 12
                new Vertice(-anchoBase, -altoBase, profundoBase),    // 13
                new Vertice(-anchoBase,  altoBase, profundoBase),    // 14
                new Vertice(-anchoBase,  altoBase, -profundoBase),   // 15

                // Cara superior
                new Vertice(-anchoBase,  altoBase, profundoBase),    // 16
                new Vertice( anchoBase,  altoBase, profundoBase),    // 17
                new Vertice( anchoBase,  altoBase, -profundoBase),   // 18
                new Vertice(-anchoBase,  altoBase, -profundoBase),   // 19

                // Cara inferior
                new Vertice(-anchoBase, -altoBase, -profundoBase),   // 20
                new Vertice( anchoBase, -altoBase, -profundoBase),   // 21
                new Vertice( anchoBase, -altoBase, profundoBase),    // 22
                new Vertice(-anchoBase, -altoBase, profundoBase),    // 23
            };

            // Posición relativa de la base (parte inferior)
            var ubicacionBase = new Vertice(0f, -1.4f, 0f);
            foreach (var vertice in verticesBase)
            {
                vertice.X += ubicacionBase.X;
                vertice.Y += ubicacionBase.Y;
                vertice.Z += ubicacionBase.Z;
            }

            this.GenerarCarasCompletas(parteBase, verticesBase, "Base", rojoVerde, verdeVerde, azulVerde);
            this.AddParte("BaseConectora", parteBase);
        }

        private void GenerarCarasCompletas(Parte seccionParte, Vertice[] vertices, string prefijo, float rojo, float verde, float azul)
        {
            var colorPrincipal = new Color4(rojo, verde, azul, 1.0f);

            // Cara frontal
            var caraFrontal = new Cara();
            for (int i = 0; i <= 3; i++)
            {
                caraFrontal.AddVertice($"front{i}", vertices[i]);
            }
            caraFrontal.Color = colorPrincipal;
            seccionParte.AddCara("CaraFrontal", caraFrontal);

            // Cara trasera
            var caraTrasera = new Cara();
            for (int i = 8; i <= 11; i++)
            {
                caraTrasera.AddVertice($"back{i}", vertices[i]);
            }
            caraTrasera.Color = new Color4(rojo * 0.7f, verde * 0.7f, azul * 0.7f, 1.0f);
            seccionParte.AddCara("CaraTrasera", caraTrasera);

            // Cara derecha
            var caraDerecha = new Cara();
            for (int i = 4; i <= 7; i++)
            {
                caraDerecha.AddVertice($"right{i}", vertices[i]);
            }
            caraDerecha.Color = new Color4(rojo * 0.8f, verde * 0.8f, azul * 0.8f, 1.0f);
            seccionParte.AddCara("CaraDerecha", caraDerecha);

            // Cara izquierda
            var caraIzquierda = new Cara();
            for (int i = 12; i <= 15; i++)
            {
                caraIzquierda.AddVertice($"left{i}", vertices[i]);
            }
            caraIzquierda.Color = new Color4(rojo * 0.6f, verde * 0.6f, azul * 0.6f, 1.0f);
            seccionParte.AddCara("CaraIzquierda", caraIzquierda);

            // Cara superior
            var caraSuperior = new Cara();
            for (int i = 16; i <= 19; i++)
            {
                caraSuperior.AddVertice($"top{i}", vertices[i]);
            }
            caraSuperior.Color = new Color4(rojo * 0.9f, verde * 0.9f, azul * 0.9f, 1.0f);
            seccionParte.AddCara("CaraSuperior", caraSuperior);

            // Cara inferior
            var caraInferior = new Cara();
            for (int i = 20; i <= 23; i++)
            {
                caraInferior.AddVertice($"bottom{i}", vertices[i]);
            }
            caraInferior.Color = new Color4(rojo * 0.5f, verde * 0.5f, azul * 0.5f, 1.0f);
            seccionParte.AddCara("CaraInferior", caraInferior);
        }
    }
}