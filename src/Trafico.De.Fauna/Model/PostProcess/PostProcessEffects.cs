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
using Microsoft.DirectX.Direct3D;
using TGC.Core.Direct3D;
using TGC.Core.Textures;
using Trafico.De.Fauna.Model.Interpolators;

namespace Trafico.De.Fauna.Model.PostProcess
{
    /// <summary>
    ///     Efectos de post procesado
    /// </summary>
    public class PostProcessEffects
    {
        //La escena usa los mismos formatos de color y profundidad que el back buffer y el depth buffer de TGC.Core
        private const Format RENDER_TARGET_FORMAT = Format.X8R8G8B8;
        private const DepthFormat DEPTH_STENCIL_FORMAT = DepthFormat.D24S8;

        private bool alarmMode;
        private readonly TGCTexture alarmTexture;
        private readonly Effect effect;
        private readonly InterpoladorLineal intLinealPlayerDead;
        private readonly InterpoladorVaiven intVaivenAlarm;
        private Surface pOldRT;
        private readonly Texture render_target2D;
        private readonly Surface renderTargetSurface;
        private readonly VertexBuffer screenQuadVB;
        private readonly Temporizador temporizadorPlayerDead;

        //Direct3D 9 no tiene texturas con multisample, asi que con antialiasing la escena se dibuja en una superficie
        //con multisample y despues se copia a render_target2D. Queda en null si el antialiasing esta apagado o la placa
        //no lo soporta, y entonces la escena se dibuja directo en render_target2D.
        private readonly Surface multiSampleTarget;
        private readonly Surface sceneTarget;

        //En Direct3D 9 el depth buffer tiene que coincidir con el render target en dimensiones y multisample. La escena
        //lleva el suyo para no depender del Device: con el del Device, si el multisample no coincide, las placas NVIDIA
        //no dibujan el personaje ni parte del nivel.
        private readonly Surface sceneDepthStencil;
        private Surface oldDepthStencil;

        /// <param name="d3dDevice">Device del juego</param>
        /// <param name="gameConfig">Configuracion del juego, de la que toma lo que usan los efectos</param>
        public PostProcessEffects(Device d3dDevice, GameConfig gameConfig)
        {
            //Se crean 2 triangulos con las dimensiones de la pantalla con sus posiciones ya transformadas
            // x = -1 es el extremo izquiedo de la pantalla, x=1 es el extremo derecho
            // Lo mismo para la Y con arriba y abajo
            // la Z en 1 simpre
            CustomVertex.PositionTextured[] vertices =
            {
                new CustomVertex.PositionTextured(-1, 1, 1, 0, 0),
                new CustomVertex.PositionTextured(1, 1, 1, 1, 0),
                new CustomVertex.PositionTextured(-1, -1, 1, 0, 1),
                new CustomVertex.PositionTextured(1, -1, 1, 1, 1)
            };
            //vertex buffer de los triangulos
            screenQuadVB = new VertexBuffer(typeof(CustomVertex.PositionTextured),
                4, d3dDevice, Usage.Dynamic | Usage.WriteOnly,
                CustomVertex.PositionTextured.Format, Pool.Default);
            screenQuadVB.SetData(vertices, 0, LockFlags.None);

            // inicializo el render target
            var width = d3dDevice.PresentationParameters.BackBufferWidth;
            var height = d3dDevice.PresentationParameters.BackBufferHeight;
            render_target2D = new Texture(d3dDevice, width, height, 1, Usage.RenderTarget, RENDER_TARGET_FORMAT,
                Pool.Default);
            //Se pide una sola vez porque cada GetSurfaceLevel devuelve una referencia nueva que hay que liberar
            renderTargetSurface = render_target2D.GetSurfaceLevel(0);

            var multiSampleType = SupportedMultiSampleType(gameConfig.antialiasing);
            if (multiSampleType != MultiSampleType.None)
            {
                multiSampleTarget = d3dDevice.CreateRenderTarget(width, height, RENDER_TARGET_FORMAT, multiSampleType,
                    0, false);
            }

            sceneTarget = multiSampleTarget ?? renderTargetSurface;
            //Se borra en cada cuadro, asi que no hace falta conservar su contenido (discard)
            sceneDepthStencil = d3dDevice.CreateDepthStencilSurface(width, height, DEPTH_STENCIL_FORMAT,
                multiSampleType, 0, true);


            //Cargar Shader de StaticMesh
            string compilationErrors;
            effect = Effect.FromFile(d3dDevice, gameConfig.shadersPath + "PostProcess.fx",
                null, null, ShaderFlags.None, null, out compilationErrors);
            if (effect == null)
            {
                throw new Exception("Error al cargar shader. Errores: " + compilationErrors);
            }

            effect.SetValue("brillo", gameConfig.brillo);

            //Configurar Technique
            //effect.Technique = "DefaultTechnique";
            effect.Technique = "AlarmaTechnique";

            //Player dead
            intLinealPlayerDead = new InterpoladorLineal();
            temporizadorPlayerDead = new Temporizador();

            //Modo alarma
            alarmTexture = TGCTexture.CreateTexture(d3dDevice,
                gameConfig.basePath + "Shaders\\efecto_alarma.png");
            intVaivenAlarm = new InterpoladorVaiven(0, 1, 5f);
            alarmMode = false;
        }

        /// <summary>
        ///     Activar modo alarma
        /// </summary>
        public void setAlarmModeEnable(bool enable)
        {
            if (enable)
            {
                effect.Technique = "AlarmaTechnique";
            }
            else
            {
                effect.Technique = "DefaultTechnique";
            }

            alarmMode = enable;
        }

        /// <summary>
        ///     Devuelve las muestras por pixel configuradas si la placa las soporta para la escena y su depth buffer.
        ///     Si no, va bajando hasta encontrar una cantidad que soporte, o devuelve None si no soporta ninguna
        /// </summary>
        private MultiSampleType SupportedMultiSampleType(int samples)
        {
            //Desde TwoSamples, el valor de cada MultiSampleType es su cantidad de muestras
            var adapter = Manager.Adapters.Default.Adapter;
            var type = (MultiSampleType)Math.Min(samples, (int)MultiSampleType.SixteenSamples);
            for (; type >= MultiSampleType.TwoSamples; type--)
            {
                var targetSupported = Manager.CheckDeviceMultiSampleType(adapter, DeviceType.Hardware,
                    RENDER_TARGET_FORMAT, true, type);
                var depthStencilSupported = Manager.CheckDeviceMultiSampleType(adapter, DeviceType.Hardware,
                    (Format)DEPTH_STENCIL_FORMAT, true, type);
                if (targetSupported && depthStencilSupported)
                {
                    return type;
                }
            }

            return MultiSampleType.None;
        }

        public void set2DRenderTarget()
        {
            var device = D3DDevice.Instance.Device;

            pOldRT = device.GetRenderTarget(0);
            oldDepthStencil = device.DepthStencilSurface;
            device.SetRenderTarget(0, sceneTarget);
            device.DepthStencilSurface = sceneDepthStencil;

            device.Clear(ClearFlags.Target | ClearFlags.ZBuffer, Color.Black, 1.0f, 0);

            device.BeginScene();
        }

        public void renderAndRestoreTarget()
        {
            var device = D3DDevice.Instance.Device;

            device.EndScene();

            if (multiSampleTarget != null)
            {
                //Al copiar la escena a la textura del post procesado, cada pixel queda con el promedio de sus muestras
                var screen = new Rectangle(0, 0, renderTargetSurface.Description.Width,
                    renderTargetSurface.Description.Height);
                device.StretchRectangle(multiSampleTarget, screen, renderTargetSurface, screen, TextureFilter.None);
            }

            //TextureLoader.Save("render_target.bmp", ImageFileFormat.Bmp, render_target2D);

            device.SetRenderTarget(0, pOldRT);
            device.DepthStencilSurface = oldDepthStencil;
            //Se liberan al volver porque GetRenderTarget y DepthStencilSurface devuelven una referencia nueva por cuadro
            pOldRT.Dispose();
            oldDepthStencil.Dispose();
            device.BeginScene();

            device.VertexFormat = CustomVertex.PositionTextured.Format;
            device.SetStreamSource(0, screenQuadVB, 0);
            effect.SetValue("render_target2D", render_target2D);

            //Parametros de modo alarma
            if (alarmMode)
            {
                effect.SetValue("textura_alarma", alarmTexture.D3DTexture);
                effect.SetValue("alarmaScaleFactor", intVaivenAlarm.update(GameModel.instance.ElapsedTime));
            }


            device.Clear(ClearFlags.Target | ClearFlags.ZBuffer, Color.Black, 1.0f, 0);
            effect.Begin(FX.None);
            effect.BeginPass(0);
            device.DrawPrimitives(PrimitiveType.TriangleStrip, 0, 2);
            effect.EndPass();
            effect.End();

            device.EndScene();
        }

        public void setPlayerDeadEffect()
        {
            temporizadorPlayerDead.setValues(3);
            intLinealPlayerDead.setValues(0, 1, 1);
            effect.Technique = "OscurecerTechnique";
        }

        /// <summary>
        ///     Dibujar siempre el ultimo cuadro de animacion que hubo con efecto de oscurecimiento
        /// </summary>
        public void renderOldFrame()
        {
            var device = D3DDevice.Instance.Device;

            var scaleFactor = intLinealPlayerDead.update(GameModel.instance.ElapsedTime);
            if (temporizadorPlayerDead.update(GameModel.instance.ElapsedTime))
            {
                //Arrancar nuevamente en el ultimo sector
                effect.Technique = "DefaultTechnique";
                GameModel.instance.currentLevel.restoreFromLoseLife();
            }
            else
            {
                device.BeginScene();

                device.VertexFormat = CustomVertex.PositionTextured.Format;
                device.SetStreamSource(0, screenQuadVB, 0);
                effect.SetValue("render_target2D", render_target2D);
                effect.SetValue("scaleFactor", scaleFactor);

                device.Clear(ClearFlags.Target | ClearFlags.ZBuffer, Color.Black, 1.0f, 0);
                effect.Begin(FX.None);
                effect.BeginPass(0);
                device.DrawPrimitives(PrimitiveType.TriangleStrip, 0, 2);
                effect.EndPass();
                effect.End();

                device.EndScene();
            }
        }
    }
}
