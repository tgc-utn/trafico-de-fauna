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

using System.Drawing;
using Microsoft.DirectX.Direct3D;
using TGC.Core.Mathematica;
using TGC.Core.Text;
using TGC.Core.Textures;
using Trafico.De.Fauna.Model.Menu;
using SystemFont = System.Drawing.Font;

namespace Trafico.De.Fauna.Model.Dialogs
{
    /// <summary>
    ///     Herramienta para mostrar un cuadro de texto simple, con poco texto y sin opciones.
    /// </summary>
    public class SimpleMessageDialog
    {
        //Texto, separado del borde del fondo
        private const float FONT_SIZE = 20;
        private const int TEXT_MARGIN = 10;
        private const int TEXT_TOP = 16;
        private static readonly Color TEXT_COLOR = Color.FromArgb(252, 250, 114);

        private readonly GameSprite background;
        private readonly Drawer2D drawer2D;
        private readonly TGCText2D text2d;

        public SimpleMessageDialog(Device device, GameScreen gameScreen)
        {
            var width = GameScreen.Width;
            var height = GameScreen.Height;
            var dialogPath = GameModel.instance.gameConfig.menuPath + "Dialogs\\";

            //Fondo del cuadro de texto
            drawer2D = new Drawer2D(device, gameScreen);
            background = new GameSprite();
            background.Texture = TGCTexture.CreateTexture(device, dialogPath + "backgroundSimpleMessage.png");
            var textureWidth = background.Texture.Width;
            var textureHeight = background.Texture.Height;
            background.Position = new TGCVector2(width / 2 - textureWidth / 2, height / 2 - textureHeight / 2);

            //Cuadro de texto
            text2d = new TGCText2D();
            text2d.Color = Color.White;
            var font = GameFonts.JungleFever(FONT_SIZE, gameScreen);
            text2d.changeFont(font);
            text2d.Position = gameScreen.ToScreen(new Point((int)background.Position.X + TEXT_MARGIN,
                (int)background.Position.Y + TEXT_TOP));
            text2d.Align = TGCText2D.TextAlign.CENTER;
            text2d.Color = TEXT_COLOR;
            text2d.Size =
                gameScreen.ToScreen(new Size(textureWidth - 2 * TEXT_MARGIN, textureHeight - 2 * TEXT_MARGIN));
        }

        /// <summary>
        ///     Configurar un nuevo texto.
        ///     Se divide en paginas segun su longitud
        /// </summary>
        public void setText(string text)
        {
            text2d.Text = text;
        }

        /// <summary>
        ///     Dibujar
        /// </summary>
        public void render()
        {
            drawer2D.BeginDrawSprite();
            drawer2D.DrawSprite(background);
            drawer2D.EndDrawSprite();

            text2d.Render();
        }

        /// <summary>
        ///     Liberar recursos
        /// </summary>
        public void dispose()
        {
            background.Dispose();
        }
    }
}
