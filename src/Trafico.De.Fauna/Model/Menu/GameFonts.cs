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

using System.Drawing.Text;
using TGC.Core.Text;

namespace Trafico.De.Fauna.Model.Menu
{
    /// <summary>
    ///     Carga las fuentes del juego (JungleFever y Spatha) desde Media\Fonts.
    ///     Las colecciones cargadas se mantienen en campos estaticos durante toda la ejecucion: Direct3D crea sus
    ///     fuentes por nombre a traves de GDI y, desde .NET Framework 4.7.2, una PrivateFontCollection liberada por
    ///     el GC des-registra la fuente de GDI, con lo cual el texto pasa a dibujarse con una fuente generica.
    /// </summary>
    public static class GameFonts
    {
        private const string FontsFolder = "Fonts\\";
        private const string JungleFeverFile = "JUNGLEFE.TTF";
        private const string SpathaFile = "spathasans.ttf";

        //El original pedia los tamaños en pixeles, pero Managed DirectX los tomaba como puntos y a 96 DPI un punto
        //son 4/3 de pixel. Se mantiene para que el texto se vea del mismo tamaño que en 2012.
        private const float PointsToPixels = 96f / 72f;

        private static PrivateFontCollection jungleFeverCollection;
        private static PrivateFontCollection spathaCollection;

        /// <summary>
        ///     Pone la fuente JungleFever, usada en el HUD y en los mensajes simples
        /// </summary>
        public static void ApplyJungleFever(TGCText2D text, float size, GameScreen gameScreen)
        {
            if (jungleFeverCollection == null)
            {
                jungleFeverCollection = Load(JungleFeverFile);
            }
            Apply(text, jungleFeverCollection, size, gameScreen);
        }

        /// <summary>
        ///     Pone la fuente Spatha, usada en los dialogos de texto
        /// </summary>
        public static void ApplySpatha(TGCText2D text, float size, GameScreen gameScreen)
        {
            if (spathaCollection == null)
            {
                spathaCollection = Load(SpathaFile);
            }
            Apply(text, spathaCollection, size, gameScreen);
        }

        private static PrivateFontCollection Load(string fileName)
        {
            var collection = new PrivateFontCollection();
            collection.AddFontFile(GameModel.instance.gameConfig.basePath + FontsFolder + fileName);
            return collection;
        }

        private static void Apply(TGCText2D text, PrivateFontCollection collection, float size, GameScreen gameScreen)
        {
            //Sin redondear, como hacia Managed DirectX al pasar los puntos a pixeles
            var pixelHeight = (int)(size * PointsToPixels * gameScreen.Scale);
            text.changeFont(collection.Families[0].Name, pixelHeight);
        }
    }
}
