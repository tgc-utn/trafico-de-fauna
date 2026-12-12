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
using System.Runtime.InteropServices;
using TGC.Core.Mathematica;

namespace Trafico.De.Fauna.Model.Menu
{
    /// <summary>
    ///     Resolucion y escalado del juego: la pantalla original de 1024x600 y como se lleva a la ventana real, para el
    ///     tamaño de la ventana, el 2D (menu, HUD y dialogos) y las fuentes.
    /// </summary>
    public class GameScreen
    {
        public const int Width = 1024;
        public const int Height = 600;

        /// <summary>
        ///     DPI de Windows con la escala al 100 %:
        ///     https://learn.microsoft.com/windows/win32/hidpi/high-dpi-desktop-application-development-on-windows
        /// </summary>
        public const float WindowsDefaultDpi = 96f;

        //Lo que sobra a los costados o arriba y abajo cuando el aspecto de la ventana no es el de 1024x600
        private float offsetX;
        private float offsetY;

        /// <summary>
        ///     Lee la escala de Windows de la pantalla de la ventana
        /// </summary>
        /// <param name="windowHandle">Ventana del juego</param>
        public GameScreen(IntPtr windowHandle)
        {
            WindowsScale = WindowDpi(windowHandle) / WindowsDefaultDpi;
        }

        /// <summary>
        ///     Escala de Windows de la pantalla de la ventana: 1 al 100 %, 1,25 al 125 %
        /// </summary>
        public float WindowsScale { get; }

        /// <summary>
        ///     Tamaño de la ventana en los modos con ventana: 1024x600 agrandado segun la escala de Windows, para que
        ///     se vea del mismo tamaño de siempre
        /// </summary>
        public Size WindowSize => new Size((int)(Width * WindowsScale), (int)(Height * WindowsScale));

        /// <summary>
        ///     Cuanto se agranda el 2D: el mayor factor con el que la pantalla de 1024x600 entra en la ventana
        /// </summary>
        public float Scale { get; private set; }

        /// <summary>
        ///     Transformacion de la pantalla de 1024x600 a la ventana, para los sprites
        /// </summary>
        public TGCMatrix Transform { get; private set; }

        /// <summary>
        ///     Calcula como se agranda el 2D para el tamaño final de la ventana
        /// </summary>
        /// <param name="gameSize">Tamaño del area donde se dibuja el juego</param>
        public void SetGameSize(Size gameSize)
        {
            Scale = Math.Min((float)gameSize.Width / Width, (float)gameSize.Height / Height);
            offsetX = (gameSize.Width - Width * Scale) / 2;
            offsetY = (gameSize.Height - Height * Scale) / 2;
            Transform = TGCMatrix.Scaling(Scale, Scale, 1) * TGCMatrix.Translation(offsetX, offsetY, 0);
        }

        /// <summary>
        ///     Posicion en la ventana de un punto de la pantalla de 1024x600, para los textos
        /// </summary>
        public Point ToScreen(Point position)
        {
            return new Point((int)(position.X * Scale + offsetX), (int)(position.Y * Scale + offsetY));
        }

        /// <summary>
        ///     Tamaño en la ventana de un tamaño de la pantalla de 1024x600, para los textos
        /// </summary>
        public Size ToScreen(Size size)
        {
            return new Size((int)(size.Width * Scale), (int)(size.Height * Scale));
        }

        /// <summary>
        ///     DPI de la pantalla donde esta la ventana
        /// </summary>
        private static float WindowDpi(IntPtr windowHandle)
        {
            try
            {
                return GetDpiForWindow(windowHandle);
            }
            catch (EntryPointNotFoundException)
            {
                //GetDpiForWindow existe desde Windows 10 1607. Antes, como en Windows 7, hay un solo DPI para todas
                //las pantallas.
                using (var graphics = Graphics.FromHwnd(windowHandle))
                {
                    return graphics.DpiY;
                }
            }
        }

        /// <summary>
        ///     DPI de la pantalla donde esta la ventana. WinForms no lo da: DeviceDpi tiene el de la pantalla principal
        ///     aunque la ventana se haya creado en otra.
        ///     https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getdpiforwindow
        /// </summary>
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
    }
}