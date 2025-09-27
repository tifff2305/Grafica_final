namespace GraficaFinal.Modelos
{
    public abstract class Interface
    {
        public abstract void Dibujar();
        public abstract void Trasladar(Vertice posicion);
        public abstract void Escalar(Vertice escala);
        public abstract void Rotar(Vertice rotacion, Vertice? centro = null);
        public abstract void Reflejar(Vertice ejes);
        
        public abstract Vertice CalcularCentro();

        public virtual void AgregarObjeto(string key, Interface inter)
        {
           
           
        }
        
    }
}