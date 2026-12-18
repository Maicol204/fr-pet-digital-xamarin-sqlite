using System.Collections.Generic;
using FRPetDigital.Core.Models;

namespace FRPetDigital.Core.Services
{
    public class ResultadoCalculo
    {
        public bool EsValido { get; set; }
        public decimal Domicilio { get; set; }
        public decimal TotalPedido { get; set; }
        public string Tramo { get; set; }
        public string MensajeError { get; set; }

        public static ResultadoCalculo Valido(decimal dom, decimal total, string tramo) =>
            new ResultadoCalculo { EsValido = true, Domicilio = dom, TotalPedido = total, Tramo = tramo };

        public static ResultadoCalculo Invalido(string error) =>
            new ResultadoCalculo { EsValido = false, MensajeError = error };
    }

    public class ServicioCalculoDomicilio
    {
        public const decimal TARIFA_BASE = 4000m;
        public const decimal RECARGO_KM = 800m;
        public const decimal LIMITE_KM = 3m;
        public const decimal RECARGO_NOCTURNO = 2000m;
        public const decimal UMBRAL_GRATIS = 80000m;
        public const decimal DISTANCIA_MAXIMA = 30m;

        public ResultadoCalculo CalcularDomicilio(decimal subtotal, decimal distanciaKm, bool esNocturno)
        {
            if (subtotal < 0m || distanciaKm < 0m || distanciaKm > DISTANCIA_MAXIMA)
                return ResultadoCalculo.Invalido("Revise que subtotal >= 0 y distancia entre 0 y 30 km.");

            if (subtotal >= UMBRAL_GRATIS)
                return ResultadoCalculo.Valido(0m, subtotal, "Gratis");

            decimal recargoDistancia = CalcularRecargoDistancia(distanciaKm);
            decimal recargoNocturno = esNocturno ? RECARGO_NOCTURNO : 0m;
            decimal domicilio = TARIFA_BASE + recargoDistancia + recargoNocturno;
            string tramo = ClasificarTramoDistancia(distanciaKm);
            return ResultadoCalculo.Valido(domicilio, subtotal + domicilio, tramo);
        }

        public decimal CalcularRecargoDistancia(decimal distanciaKm) =>
            distanciaKm > LIMITE_KM ? (distanciaKm - LIMITE_KM) * RECARGO_KM : 0m;

        public string ClasificarTramoDistancia(decimal distanciaKm)
        {
            if (distanciaKm >= 0m && distanciaKm <= 3m) return "Local (0-3 km)";
            else if (distanciaKm > 3m && distanciaKm <= 10m) return "Intermedio (>3-10 km)";
            else if (distanciaKm > 10m && distanciaKm <= 30m) return "Lejano (>10-30 km)";
            else return "Fuera de rango";
        }

        public ResumenDia TotalizarPedidos(IEnumerable<PedidoDomicilio> pedidos)
        {
            int cantidad = 0, gratuitos = 0;
            decimal sumaDomicilios = 0m, sumaTotales = 0m;
            if (pedidos == null) return new ResumenDia();
            foreach (var p in pedidos)
            {
                cantidad++;
                sumaDomicilios += p.Domicilio;
                sumaTotales += p.TotalPedido;
                if (p.Domicilio == 0m) gratuitos++;
            }
            decimal promedio = cantidad > 0 ? sumaTotales / cantidad : 0m;
            return new ResumenDia
            {
                Cantidad = cantidad,
                Gratuitos = gratuitos,
                SumaDomicilios = sumaDomicilios,
                Promedio = promedio
            };
        }
    }
}
