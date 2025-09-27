using System.Collections.Generic;
using OpenTK.Graphics;

namespace GraficaFinal.Modelos
{
    public class Objeto : Interface
    {
        public Dictionary<string, Parte> Partes { get; set; } = new Dictionary<string, Parte>();
        public Color4 Color { get; set; }

        public Objeto(Dictionary<string, Parte> partes)
        {
            Partes = partes;
        }

        public Objeto() { }

        public void AddParte(string key, Parte parte)
        {
            Partes.Add(key, parte);
        }

        public void RemoveParte(string key)
        {
            Partes.Remove(key);
        }

        public Parte GetParte(string key)
        {
            return Partes[key];
        }

        public override void Dibujar()
        {
            foreach (var parte in Partes.Values)
            {
                parte.Dibujar();
            }
        }

        public override void Trasladar(Vertice posicion)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Trasladar(posicion);
            }
        }

        public override void Escalar(Vertice escala)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Escalar(escala);
            }
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Rotar(rotacion, centro);
            }
        }
        
        public override void Reflejar(Vertice ejes)
        {
            foreach (var parte in Partes.Values)
            {
                parte.Reflejar(ejes);
            }
        }

        public override Vertice CalcularCentro()
        {
            if (Partes.Count == 0) return new Vertice();

            float sumaX = 0, sumaY = 0, sumaZ = 0;
            foreach (var parte in Partes.Values)
            {
                Vertice centroParte = parte.CalcularCentro();
                sumaX += centroParte.X;
                sumaY += centroParte.Y;
                sumaZ += centroParte.Z;
            }
            return new Vertice(sumaX / Partes.Count, sumaY / Partes.Count, sumaZ / Partes.Count);
        }
    }
}