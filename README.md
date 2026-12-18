# FR Pet Digital – Aplicación Móvil Multiplataforma (Xamarin.Forms + SQLite)

Proyecto final de **Electiva Profesional IV – Programación para Móviles** (Corporación Universitaria Americana, Sede Medellín).

## Estructura de la solución
- `src/FRPetDigital.Core/`: Proyecto compartido (.NET Standard 2.0) con modelos, lógica de negocio (`ServicioCalculoDomicilio`), contrato `IRutaBaseDatosService`, vistas XAML y repositorio SQLite.
- `src/FRPetDigital.Android/`: Proyecto cabezal Android (`MainActivity.cs`, `AndroidManifest.xml`, `RutaBaseDatosAndroid.cs`).
- `src/FRPetDigital.iOS/`: Proyecto cabezal iOS (`AppDelegate.cs`, `Info.plist`, `RutaBaseDatosIos.cs`).

## Autor
Ferney Estiven Roman Londoño — C.C. 1020478870
