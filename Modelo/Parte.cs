using System.Collections.Generic;
using OpenTK.Graphics;

namespace GraficaFinal.Modelos
{
    public class Parte : Interface
    {
        public Dictionary<string, Cara> Caras { get; set; } = new Dictionary<string, Cara>();
        public Color4 Color { get; set; }

        public Parte() { }

        public Parte(Dictionary<string, Cara> caras)
        {
            Caras = caras;
        }

        public void AddCara(string key, Cara cara)
        {
            Caras.Add(key, cara);
        }

        public void RemoveCara(string key)
        {
            Caras.Remove(key);
        }

        public Cara GetCara(string key)
        {
            return Caras[key];
        }

        public override void Dibujar()
        {
            foreach (var cara in Caras.Values)
            {
                cara.Dibujar();
            }
        }

        public override void Trasladar(Vertice posicion)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Trasladar(posicion);
            }
        }

        public override void Escalar(Vertice escala)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Escalar(escala);
            }
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Rotar(rotacion, centro);
            }
        }
        public override void Reflejar(Vertice ejes)
        {
            foreach (var cara in Caras.Values)
            {
                cara.Reflejar(ejes);
            }
        }
        public override Vertice CalcularCentro()
        {
            if (Caras.Count == 0) return new Vertice();

            float sumaX = 0, sumaY = 0, sumaZ = 0;
            foreach (var cara in Caras.Values)
            {
                Vertice centroCara = cara.CalcularCentro();
                sumaX += centroCara.X;
                sumaY += centroCara.Y;
                sumaZ += centroCara.Z;
            }
            return new Vertice(sumaX / Caras.Count, sumaY / Caras.Count, sumaZ / Caras.Count);
        }
    }
}