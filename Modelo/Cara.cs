using System;
using System.Collections.Generic;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK;
namespace GraficaFinal.Modelos
{
    public class Cara : Interface
    {
        public Dictionary<string, Vertice> Vertices { get; set; } = new Dictionary<string, Vertice>();
        public Vertice Centro { get; set; } = new Vertice();
        public Color4 Color { get; set; }

        public Cara() { }

        public Cara(Dictionary<string, Vertice> vertices, Color4 color)
        {
            Vertices = vertices;
            Color = color;
        }

        public void AddVertice(string key, Vertice vertice)
        {
            Vertices.Add(key, vertice);
        }

        public void RemoveVertice(string key)
        {
            Vertices.Remove(key);
        }
        public Vertice GetVertice(string key)
        {
            return Vertices[key];
        }

        public override void Dibujar()
        {
            GL.Begin(PrimitiveType.Polygon);
            GL.Color4(Color);
            foreach (var vertice in Vertices.Values)
            {
                GL.Vertex3(vertice.X, vertice.Y, vertice.Z);
            }
            GL.End();
        }

        public override void Trasladar(Vertice posicion)
        {
            foreach (var vertice in Vertices.Values)
            {
                vertice.X += posicion.X;
                vertice.Y += posicion.Y;
                vertice.Z += posicion.Z;
            }
        }

        public override void Escalar(Vertice escala)
        {
            foreach (var vertice in Vertices.Values)
            {
                vertice.X *= escala.X;
                vertice.Y *= escala.Y;
                vertice.Z *= escala.Z;
            }
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            if (centro == null)
            {
                centro = new Vertice(0, 0, 0);
            }

            Vector3 centroVector = new Vector3(centro.X, centro.Y, centro.Z);

            var matrizRotacion =
                Matrix4.CreateTranslation(-centroVector) *
                Matrix4.CreateRotationY(MathHelper.DegreesToRadians(rotacion.X)) *
                Matrix4.CreateRotationX(MathHelper.DegreesToRadians(-rotacion.Y)) *
                Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(-rotacion.Z)) *
                Matrix4.CreateTranslation(centroVector);

            foreach (var vertice in Vertices.Values)
            {
                var posicion = new Vector4(vertice.X, vertice.Y, vertice.Z, 1.0f);
                posicion = Vector4.Transform(posicion, matrizRotacion);
                vertice.X = posicion.X;
                vertice.Y = posicion.Y;
                vertice.Z = posicion.Z;
            }


        }
        public override void Reflejar(Vertice ejes)
        {
            foreach (var vertice in Vertices.Values)
            {
                if (ejes.X != 0)
                    vertice.X = -vertice.X;
                if (ejes.Y != 0)
                    vertice.Y = -vertice.Y;
                if (ejes.Z != 0)
                    vertice.Z = -vertice.Z;
            }
        }
        
        public override Vertice CalcularCentro()
        {
            if (Vertices.Count == 0) return new Vertice();

            float sumaX = 0, sumaY = 0, sumaZ = 0;
            foreach (var vertice in Vertices.Values)
            {
                sumaX += vertice.X;
                sumaY += vertice.Y;
                sumaZ += vertice.Z;
            }

            return new Vertice(sumaX / Vertices.Count, sumaY / Vertices.Count, sumaZ / Vertices.Count);
        }
    }
}