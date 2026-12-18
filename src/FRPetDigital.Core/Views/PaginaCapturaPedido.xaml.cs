using System;
using System.Collections.Generic;
using System.Globalization;
using Xamarin.Forms;
using FRPetDigital.Core.Models;
using FRPetDigital.Core.Repositories;
using FRPetDigital.Core.Services;

namespace FRPetDigital.Core.Views
{
    public partial class PaginaCapturaPedido : ContentPage
    {
        private readonly ServicioCalculoDomicilio _servicioCalculo = new ServicioCalculoDomicilio();
        private readonly RepositorioPedidos _repositorio = new RepositorioPedidos();
        private decimal _subtotalVal;
        private decimal _distanciaVal;

        public PaginaCapturaPedido()
        {
            InitializeComponent();
            selector_categoria.ItemsSource = new List<string> { "Alimento", "Arena Sanitaria", "Accesorios", "Higiene" };
        }

        private List<string> ValidarFormularioCompleto()
        {
            var errores = new List<string>();
            if (string.IsNullOrWhiteSpace(campo_cliente.Text) ||
                string.IsNullOrWhiteSpace(campo_subtotal.Text) ||
                string.IsNullOrWhiteSpace(campo_distancia_km.Text) ||
                selector_categoria.SelectedIndex < 0)
            {
                errores.Add("Por favor complete todos los campos obligatorios.");
                return errores;
            }
            if (!decimal.TryParse(campo_subtotal.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out _subtotalVal) ||
                !decimal.TryParse(campo_distancia_km.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out _distanciaVal))
            {
                errores.Add("Ingrese únicamente números válidos en subtotal y km.");
            }
            return errores;
        }

        private async void OnGuardarPedidoClicked(object sender, EventArgs e)
        {
            boton_calcular_domicilio.IsEnabled = false;
            indicador_progreso.IsRunning = true;
            try
            {
                var errores = ValidarFormularioCompleto();
                if (errores.Count > 0)
                {
                    texto_mensaje_validacion.Text = string.Join("\n", errores);
                    return;
                }
                var calc = _servicioCalculo.CalcularDomicilio(_subtotalVal, _distanciaVal, interruptor_nocturno.IsToggled);
                if (!calc.EsValido)
                {
                    texto_mensaje_validacion.Text = calc.MensajeError;
                    return;
                }
                var pedido = new PedidoDomicilio
                {
                    ClienteNombre = campo_cliente.Text.Trim(),
                    CategoriaId = selector_categoria.SelectedIndex + 1,
                    Subtotal = _subtotalVal,
                    DistanciaKm = _distanciaVal,
                    EsNocturno = interruptor_nocturno.IsToggled,
                    Domicilio = calc.Domicilio,
                    TotalPedido = calc.TotalPedido,
                    FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };
                await _repositorio.GuardarAsync(pedido);
                texto_mensaje_validacion.Text = string.Empty;
                await DisplayAlert("Éxito", $"Pedido guardado. Domicilio: ${calc.Domicilio:N0} | Total: ${calc.TotalPedido:N0}", "Aceptar");
            }
            finally
            {
                indicador_progreso.IsRunning = false;
                boton_calcular_domicilio.IsEnabled = true;
            }
        }
    }
}
