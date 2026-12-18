using System;
using System.IO;
using FRPetDigital.Core.Services;

[assembly: Xamarin.Forms.Dependency(typeof(FRPetDigital.Droid.Services.RutaBaseDatosAndroid))]
namespace FRPetDigital.Droid.Services
{
    public class RutaBaseDatosAndroid : IRutaBaseDatosService
    {
        public string ObtenerRutaArchivo(string nombreArchivo)
        {
            string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            return Path.Combine(carpeta, nombreArchivo);
        }
    }
}
