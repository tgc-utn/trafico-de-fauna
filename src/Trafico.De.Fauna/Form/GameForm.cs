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
using System.Threading;
using System.Windows.Forms;
using Microsoft.DirectX.Direct3D;
using TGC.Core.Direct3D;
using TGC.Core.Example;
using TGC.Core.Input;
using TGC.Core.Shaders;
using TGC.Core.Sound;
using TGC.Core.Textures;
using Trafico.De.Fauna.Model;
using Trafico.De.Fauna.Model.Menu.Error;

namespace Trafico.De.Fauna.Form
{
    /// <summary>
    ///     Formulario principal de la aplicación
    /// </summary>
    public partial class GameForm : System.Windows.Forms.Form
    {
        public GameForm()
        {
            InitializeComponent();
            // TODO: check this.
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque, true);
        }

        /// <summary>
        ///     Ejemplo del juego a correr
        /// </summary>
        private TGCExample Modelo { get; set; }

        /// <summary>
        ///     Obtener o parar el estado del RenderLoop.
        /// </summary>
        private bool ApplicationRunning { get; set; }

        /// <summary>
        ///     Permite manejar el sonido
        /// </summary>
        private TGCDirectSound DirectSound { get; set; }

        /// <summary>
        ///     Permite manejar los inputs de la computadora
        /// </summary>
        private TgcD3dInput Input { get; set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            //FullScreen, van en este orden para que queda oculta la barra de Windows.
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            //this.WindowState = FormWindowState.Maximized;

            //OriginalBorderStyle
            //this.FormBorderStyle = FormBorderStyle.Sizable;

            //Iniciar graficos
            InitGraphics();
            //Si fallo la carga ya se mostro el error y no hay Modelo, no se sigue
            if (!ApplicationRunning)
            {
                return;
            }

            //Titulo de la ventana principal
            Text = Modelo.Name + @" - " + Modelo.Description;

            //Focus panel3D
            panel3D.Focus();
        }

        /// <summary>
        ///     Se mostro el form por primera vez
        /// </summary>
        private void MainForm_Shown(object sender, EventArgs e)
        {
            //Cierre de una carga fallida en Load. En Load liberaria el form antes de que termine de mostrarse
            if (!ApplicationRunning)
            {
                Close();
                return;
            }

            //Inicio el ciclo de Render
            InitRenderLoop();
        }

        /// <summary>
        ///     Cerrando el formulario
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ApplicationRunning)
            {
                ShutDown();
            }
        }

        /// <summary>
        ///     Inicio todos los objetos necesarios para cargar el ejemplo y directx
        /// </summary>
        public void InitGraphics()
        {
            //Se inicio la aplicacion
            ApplicationRunning = true;

            //Inicio Device
            D3DDevice.Instance.InitializeD3DDevice(panel3D);

            //Compatibilidad con el TgcViewer original, que creaba el Device sin antialiasing (multisample).
            //TGC.Core lo activa si la placa lo soporta, pero el juego dibuja la escena en un render target sin
            //multisample (PostProcessEffects) usando el depth buffer del Device, y en Direct3D 9 los dos tienen que
            //coincidir: en placas NVIDIA no se dibujaban el personaje y parte del nivel.
            //Se hace antes de crear cualquier recurso de video, porque el Reset los invalidaria.
            var presentParameters = D3DDevice.Instance.Device.PresentationParameters;
            presentParameters.MultiSample = MultiSampleType.None;
            D3DDevice.Instance.Device.Reset(presentParameters);

            //Compatibilidad con el TgcViewer original, que siempre activaba los point sprites.
            //TGC.Core solo lo hace con ParticlesEnabled y sin ellos no se ven las particulas.
            D3DDevice.Instance.ParticlesEnabled = true;

            //Inicio inputs
            Input = new TgcD3dInput();
            Input.Initialize(this, panel3D);

            //Inicio sonido
            DirectSound = new TGCDirectSound();
            DirectSound.InitializeD3DDevice(panel3D);

            //Directorio del ejecutable
            var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;

            //Cargar shaders del framework
            TGCShaders.Instance.LoadCommonShaders(currentDirectory + Game.Default.ShadersDirectory, D3DDevice.Instance);

            //Juego a ejecutar
            Modelo = new GameModel(currentDirectory + Game.Default.MediaDirectory,
                currentDirectory + Game.Default.ShadersDirectory);

            //Cargar juego
            ExecuteModel();
        }

        /// <summary>
        ///     Comienzo el loop del juego
        /// </summary>
        public void InitRenderLoop()
        {
            try
            {
                while (ApplicationRunning)
                {
                    //Renderizo si es que hay un ejemplo activo
                    if (Modelo != null)
                    {
                        //Solo renderizamos si la aplicacion tiene foco, para no consumir recursos innecesarios
                        if (ApplicationActive())
                        {
                            Modelo.Tick();

                            if (GameModel.instance.currentGameMode == GameMode.GameExit)
                            {
                                Close();
                            }
                        }
                        else
                        {
                            //Si no tenemos el foco, dormir cada tanto para no consumir gran cantidad de CPU
                            Thread.Sleep(100);
                        }
                    }

                    // Process application messages
                    Application.DoEvents();
                }
            }
            catch (Exception e)
            {
                //Error Window
                using (var errorWindow = new ErrorWindow())
                {
                    errorWindow.showError(e.Message, e);
                }
                ShutDown();
                Close();
            }
        }

        /// <summary>
        ///     Indica si la aplicacion esta activa.
        ///     Busca si la ventana principal tiene foco o si alguna de sus hijas tiene.
        /// </summary>
        public bool ApplicationActive()
        {
            if (ContainsFocus)
            {
                return true;
            }

            foreach (var form in OwnedForms)
            {
                if (form.ContainsFocus)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        ///     Arranca a ejecutar un ejemplo.
        ///     Para el ejemplo anterior, si hay alguno.
        /// </summary>
        public void ExecuteModel()
        {
            //Ejecutar Init
            try
            {
                Modelo.ResetDefaultConfig();
                Modelo.FPSText = false;
                Modelo.AxisLinesEnable = false;
                Modelo.DirectSound = DirectSound;
                Modelo.Input = Input;
                Modelo.Init();
                panel3D.Focus();
            }
            catch (Exception e)
            {
                //Error Window
                using (var errorWindow = new ErrorWindow())
                {
                    errorWindow.showError(e.Message, e);
                }
                ShutDown();
            }
        }

        /// <summary>
        ///     Deja de ejecutar el ejemplo actual
        /// </summary>
        public void StopCurrentExample()
        {
            if (Modelo != null)
            {
                Modelo.Dispose();
                Modelo = null;
            }
        }

        /// <summary>
        ///     Finalizar aplicacion
        /// </summary>
        public void ShutDown()
        {
            ApplicationRunning = false;

            if (Modelo != null)
            {
                StopCurrentExample();
            }

            //Liberar Device al finalizar la aplicacion
            D3DDevice.Instance.Dispose();
            TexturesPool.Instance.ClearAll();
        }
    }
}
