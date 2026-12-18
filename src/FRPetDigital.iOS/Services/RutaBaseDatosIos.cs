using System;
using System.IO;
using FRPetDigital.Core.Services;

[assembly: Xamarin.Forms.Dependency(typeof(FRPetDigital.iOS.Services.RutaBaseDatosIos))]
namespace FRPetDigital.iOS.Services
{
    public class RutaBaseDatosIos : IRutaBaseDatosService
    {
        public string ObtenerRutaArchivo(string nombreArchivo)
        {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            string library = Path.Combine(docs, "..", "Library", "Databases");
            if (!Directory.Exists(library)) Directory.CreateDirectory(library);
            return Path.Combine(library, nombreArchivo);
        }
    }
}
