using Newtonsoft.Json;
using System.IO;
using GraficaFinal.Modelos;

namespace GraficaFinal.Utilidades
{
    public static class Serializador
    {
        private static readonly string DirectorioObjetos = "Obj_Serializados";

        public static void SerializarObjeto(Objeto instanciaObjeto, string nombreArchivo)
        {
            if (!Directory.Exists(DirectorioObjetos))
            {
                Directory.CreateDirectory(DirectorioObjetos);
            }

            string contenidoJson = JsonConvert.SerializeObject(instanciaObjeto, Formatting.Indented);
            File.WriteAllText(Path.Combine(DirectorioObjetos, $"{nombreArchivo}.json"), contenidoJson);
        }

        public static Objeto DeserializarObjeto(string nombreArchivo)
        {
            string rutaCompleta = Path.Combine(DirectorioObjetos, $"{nombreArchivo}.json");

            if (!File.Exists(rutaCompleta))
            {
                return new Objeto();
            }

            string contenidoJson = File.ReadAllText(rutaCompleta);
            return JsonConvert.DeserializeObject<Objeto>(contenidoJson) ?? new Objeto();
        }

        public static Objeto CargarOCrear<T>(string identificadorArchivo) where T : Objeto, new()
        {
            string rutaArchivo = Path.Combine(DirectorioObjetos, $"{identificadorArchivo}.json");

            if (File.Exists(rutaArchivo))
            {
                try
                {
                    string datosJson = File.ReadAllText(rutaArchivo);
                    var objetoCargado = JsonConvert.DeserializeObject<T>(datosJson);
                    return objetoCargado ?? new T();
                }
                catch
                {
                    // Si hay error en la deserialización, crear nuevo objeto
                    var objetoNuevo = new T();
                    SerializarObjeto(objetoNuevo, identificadorArchivo);
                    return objetoNuevo;
                }
            }
            else
            {
                // Si no existe el archivo, crear y guardar nuevo objeto
                if (!Directory.Exists(DirectorioObjetos))
                {
                    Directory.CreateDirectory(DirectorioObjetos);
                }

                var objetoCreado = new T();
                SerializarObjeto(objetoCreado, identificadorArchivo);
                return objetoCreado;
            }
        }

    }
}