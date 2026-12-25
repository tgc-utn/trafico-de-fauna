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
using Trafico.De.Fauna.Model.Menu;
using Trafico.De.Fauna.Model.Menu.Error;

namespace Trafico.De.Fauna.Form
{
    /// <summary>
    ///     Formulario principal de la aplicación
    /// </summary>
    public partial class GameForm : System.Windows.Forms.Form
    {
        private const string IconResource = "Icon.ico";

        public GameForm()
        {
            InitializeComponent();
            //El mismo Icon.ico del exe.
            Icon = new Icon(typeof(Program), IconResource);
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

        /// <summary>
        ///     Configuracion del juego
        /// </summary>
        private GameConfig GameConfig { get; set; }

        /// <summary>
        ///     Resolucion y escalado del juego
        /// </summary>
        private GameScreen GameScreen { get; set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            //FullScreen, van en este orden para que queda oculta la barra de Windows.
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            //this.WindowState = FormWindowState.Maximized;

            //OriginalBorderStyle
            //this.FormBorderStyle = FormBorderStyle.Sizable;

            //La configuracion se lee antes de crear el Device porque de ella sale el modo de la ventana
            var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                GameConfig = new GameConfig(currentDirectory + Game.Default.MediaDirectory, Game.Default.ConfigFile,
                    currentDirectory + Game.Default.ShadersDirectory);
            }
            catch (Exception ex)
            {
                using (var errorWindow = new ErrorWindow())
                {
                    errorWindow.showError(ex.Message, ex);
                }
                return;
            }

            GameScreen = new GameScreen(Handle);

            //El tamaño se fija antes de InitGraphics porque el Device toma el del panel al crearse.
            if (GameConfig.windowMode == WindowMode.FullScreen)
            {
                Bounds = Screen.FromControl(this).Bounds;
            }
            else
            {
                if (GameConfig.windowMode == WindowMode.Window)
                {
                    //Tamaño fijo: cambiarlo necesitaria un Reset del Device y recrear los recursos de video
                    FormBorderStyle = FormBorderStyle.FixedSingle;
                    MaximizeBox = false;
                }

                var gameSize = GameScreen.WindowSize;
                ClientSize = gameSize;
                //WinForms calcula la barra de titulo con la escala de la pantalla principal y el area del juego puede
                //quedar distinta de gameSize: se corrige la ventana por la diferencia, medida con el panel
                Size += gameSize - panel3D.Size;

                //Se centra en la pantalla donde esta la ventana, la misma de la que sale la escala. No se usa
                //CenterToScreen de WinForms porque centra en la pantalla donde esta el mouse, que con dos monitores
                //puede ser otra
                var area = Screen.FromControl(this).WorkingArea;
                Location = new Point(area.X + (area.Width - Width) / 2, area.Y + (area.Height - Height) / 2);
            }

            //Con el tamaño final del panel, que es el que toma el Device
            GameScreen.SetGameSize(panel3D.Size);

            //Iniciar graficos
            try
            {
                InitGraphics();
            }
            catch (Exception ex)
            {
                using (var errorWindow = new ErrorWindow())
                {
                    errorWindow.showError(ex.Message, ex);
                }
                ShutDown();
                return;
            }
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
        ///     Procesa los mensajes que Windows le manda a la ventana
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            //En modo ventana, la tecla Alt activa el menu de la barra de titulo y el juego deja de recibir
            //las flechas y el Enter
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_KEYMENU = 0xF100;
            //Windows usa los 4 bits bajos de WParam internamente, el comando esta en el resto
            const int SC_MASK = 0xFFF0;
            if (m.Msg == WM_SYSCOMMAND && (m.WParam.ToInt32() & SC_MASK) == SC_KEYMENU)
            {
                return;
            }

            base.WndProc(ref m);
        }

        /// <summary>
        ///     Inicio todos los objetos necesarios para cargar el ejemplo y directx
        /// </summary>
        public void InitGraphics()
        {
            //Se inicio la aplicacion
            ApplicationRunning = true;

            //Sin antialiasing en el back buffer: todo el 3D se dibuja en el render target de PostProcessEffects, que
            //tiene su propio antialiasing, y al back buffer solo llega el 2D. Ahorra rendimiento sin cambiar la imagen.
            D3DDevice.Instance.MultiSample = MultiSampleType.None;

            D3DDevice.Instance.VSync = GameConfig.vsync;

            //Inicio Device
            D3DDevice.Instance.InitializeD3DDevice(panel3D);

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
                currentDirectory + Game.Default.ShadersDirectory, GameConfig, GameScreen);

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
