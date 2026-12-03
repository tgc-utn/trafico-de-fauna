/*
Copyright 2012 Educ.ar S.E.

This file is part of "Trafico de Fauna".

"Trafico de Fauna" is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

"Trafico de Fauna" is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with "Trafico de Fauna".  If not, see <http://www.gnu.org/licenses/>.
*/

using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.DirectX;

namespace Trafico.De.Fauna.Model.Menu.Error
{
    /// <summary>
    ///     Ventana de errores
    /// </summary>
    public partial class ErrorWindow : System.Windows.Forms.Form
    {
        /// <summary>
        ///     Negrita para las etiquetas
        /// </summary>
        private readonly Font bold;

        public ErrorWindow()
        {
            InitializeComponent();
            buttonCerrar.TabIndex = 0;
            bold = new Font(exception.Font, FontStyle.Bold);
        }

        public void showError(string descripcion, Exception exception)
        {
            this.descripcion.Text = descripcion;
            if (exception != null)
            {
                for (var e = exception; e != null; e = e.InnerException)
                {
                    if (e != exception)
                    {
                        this.exception.AppendText(Environment.NewLine);
                        AppendLine("Causado por:", "");
                    }

                    AppendLine("Mensaje: ", e.Message);
                    //Tipo y codigo identifican el error.
                    //El codigo en hexadecimal, como lo muestra Microsoft:
                    //https://learn.microsoft.com/dotnet/api/system.exception.hresult
                    AppendLine("Tipo: ", e.GetType().FullName);
                    AppendLine("Codigo: ", "0x" + e.HResult.ToString("X8"));
                    //Nombre del codigo en Direct3D, solo para errores de DirectX:
                    //https://learn.microsoft.com/windows/win32/direct3d9/d3derr
                    if (e is DirectXException directXException)
                    {
                        AppendLine("Error de DirectX: ", directXException.ErrorString);
                    }

                    AppendLine("Origen: ", e.Source);
                    AppendLine("Pila de llamadas:", "");
                    this.exception.AppendText(e.StackTrace + Environment.NewLine);
                }
            }

            Cursor.Show();
            ShowDialog();
            buttonCerrar.Focus();
        }

        /// <summary>
        ///     Agrega una linea al detalle de la excepcion: la etiqueta en negrita y el valor normal
        /// </summary>
        private void AppendLine(string label, string value)
        {
            exception.SelectionFont = bold;
            exception.AppendText(label);
            exception.SelectionFont = exception.Font;
            exception.AppendText(value + Environment.NewLine);
        }

        private void buttonCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ErrorWindow_FormClosed(object sender, FormClosedEventArgs e)
        {
            bold.Dispose();
        }
    }
}
