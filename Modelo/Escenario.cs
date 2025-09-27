using System.Collections.Generic;
using OpenTK.Graphics;

namespace GraficaFinal.Modelos
{
    public class Escenario : Interface
    {
        public Dictionary<string, Objeto> Objetos { get; set; } = new Dictionary<string, Objeto>();
        public Color4 Color { get; set; }

        public Escenario() { }

        public Escenario(Dictionary<string, Objeto> objetos)
        {
            Objetos = objetos;
        }

        public void AddObjeto(string key, Objeto objeto)
        {
            Objetos.Add(key, objeto);
        }

        public void RemoveObjeto(string key)
        {
            Objetos.Remove(key);
        }

        public Objeto GetObjeto(string key)
        {
            return Objetos[key];
        }

        public override void Dibujar()
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Dibujar();
            }
        }

        public override void Trasladar(Vertice posicion)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Trasladar(posicion);
            }
        }

        public override void Escalar(Vertice escala)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Escalar(escala);
            }
        }

        public override void Rotar(Vertice rotacion, Vertice? centro = null)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Rotar(rotacion, centro);
            }
        }
        public override void Reflejar(Vertice ejes)
        {
            foreach (var objeto in Objetos.Values)
            {
                objeto.Reflejar(ejes);
            }
        }
        public override Vertice CalcularCentro()
        {
            if (Objetos.Count == 0) return new Vertice();

            float sumaX = 0, sumaY = 0, sumaZ = 0;
            foreach (var objeto in Objetos.Values)
            {
                Vertice centroObjeto = objeto.CalcularCentro();
                sumaX += centroObjeto.X;
                sumaY += centroObjeto.Y;
                sumaZ += centroObjeto.Z;
            }
            return new Vertice(sumaX / Objetos.Count, sumaY / Objetos.Count, sumaZ / Objetos.Count);
        }

        public override void AgregarObjeto(string key, Interface inter)
        {
            if (inter is Objeto obj)
            {
                AddObjeto(key, obj);
            }
        }
    }
}