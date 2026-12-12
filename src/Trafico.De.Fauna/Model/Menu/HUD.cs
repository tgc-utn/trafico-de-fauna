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
using Microsoft.DirectX.DirectInput;
using TGC.Core.Mathematica;
using TGC.Core.Text;
using TGC.Core.Textures;
using Trafico.De.Fauna.Model.Interpolators;
using Trafico.De.Fauna.Model.ItemsAnimal;
using Device = Microsoft.DirectX.Direct3D.Device;
using SystemFont = System.Drawing.Font;

namespace Trafico.De.Fauna.Model.Menu
{
    /// <summary>
    ///     Controles visuales del juego
    /// </summary>
    public class HUD
    {
        //Los iconos miden 64x64 y van arriba, separados del borde
        private const int ICON_SIZE = 64;
        private const int ICON_TOP = 2;

        //Los contadores van a la derecha de su icono, a la mitad de su altura
        private const int COUNTER_TOP = 20;
        private const int COUNTER_HEIGHT = 100;
        private const float FONT_SIZE = 24;

        //Bananas, arriba a la izquierda
        private const int BANANAS_LEFT = 2;
        private const int BANANAS_COUNTER_GAP = 3;
        private const int BANANAS_COUNTER_WIDTH = 200;

        //Vidas, arriba al centro
        private const int LIVES_COUNTER_GAP = 4;
        private const int LIVES_COUNTER_WIDTH = 100;

        //Animales liberados, arriba a la derecha
        private const int ITEMS_ANIMAL_COUNTER_RIGHT = 160;
        private const int ITEMS_ANIMAL_COUNTER_GAP = 20;
        private const int ITEMS_ANIMAL_COUNTER_WIDTH = 150;

        //Llaves, en columna a la derecha debajo de los contadores
        private const int KEYS_RIGHT = 70;
        private const int KEYS_TOP = 100;
        private const int KEYS_SPACING = 40;

        //Nombre del sector, abajo a la izquierda
        private const int SECTOR_NAME_MARGIN = 50;
        private const int SECTOR_NAME_WIDTH = 500;
        private const int SECTOR_NAME_HEIGHT = 50;

        //Velocidad con la que lo que se agarra vuela hasta su contador
        private const float BANANA_SPEED = 1500f;
        private const float LIFE_SPEED = 400f;
        private const float ITEM_ANIMAL_SPEED = 1000f;
        private readonly Drawer2D drawer2D;
        private readonly Position2dInterpolator interpoladorBananaAgarrada;
        private readonly Position2dInterpolator interpoladorItemAnimalLiberado;
        private readonly Position2dInterpolator interpoladorLifeAgarrada;
        private readonly Position2dInterpolator interpoladorVariasBananasAgarradas;
        private readonly TGCVector2 SCREEN_CENTRAL_POS;
        private readonly GameSprite spriteBananaAgarrada;
        private readonly GameSprite spriteContadorBananas;
        private readonly GameSprite spriteItemAnimal;
        private readonly GameSprite spriteItemAnimalLiberado;
        private readonly GameSprite spriteLife;
        private readonly GameSprite spriteLifeAgarrada;
        private readonly GameSprite spriteLlaveAmarilla;
        private readonly GameSprite spriteLlaveRoja;
        private readonly GameSprite spriteLlaveVerde;
        private readonly GameSprite spriteVariasBananasAgarradas;

        private readonly TGCText2D textoContadorBananas;
        private readonly TGCText2D textoContadorItemsAnimal;
        private readonly TGCText2D textoContadorVidas;
        private readonly TGCText2D textoCurrentSectorName;

        public HUD(Device device, GameScreen gameScreen)
        {
            var width = GameScreen.Width;
            var height = GameScreen.Height;
            SCREEN_CENTRAL_POS = new TGCVector2(width / 2, height / 2);

            var hudPath = GameModel.instance.gameConfig.menuPath + "HUD\\";
            drawer2D = new Drawer2D(device, gameScreen);


            //Sprite para contador de bananas
            spriteContadorBananas = new GameSprite();
            spriteContadorBananas.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_bananas.png");
            spriteContadorBananas.Position = new TGCVector2(BANANAS_LEFT, ICON_TOP);

            //Contador de bananas
            textoContadorBananas = new TGCText2D();
            textoContadorBananas.Color = Color.White;
            textoContadorBananas.Align = TGCText2D.TextAlign.LEFT;
            textoContadorBananas.Position =
                gameScreen.ToScreen(new Point(BANANAS_LEFT + ICON_SIZE + BANANAS_COUNTER_GAP, COUNTER_TOP));
            textoContadorBananas.Size = gameScreen.ToScreen(new Size(BANANAS_COUNTER_WIDTH, COUNTER_HEIGHT));
            textoContadorBananas.Text = ": 0";
            GameFonts.ApplyJungleFever(textoContadorBananas, FONT_SIZE, gameScreen);

            //Sprite items animal liberados
            spriteItemAnimal = new GameSprite();
            spriteItemAnimal.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_items_animal.png");
            spriteItemAnimal.Position = new TGCVector2(
                width - ITEMS_ANIMAL_COUNTER_RIGHT - ITEMS_ANIMAL_COUNTER_GAP - ICON_SIZE, ICON_TOP);

            //Contador de items animal liberados
            textoContadorItemsAnimal = new TGCText2D();
            textoContadorItemsAnimal.Color = Color.White;
            textoContadorItemsAnimal.Align = TGCText2D.TextAlign.LEFT;
            textoContadorItemsAnimal.Position =
                gameScreen.ToScreen(new Point(width - ITEMS_ANIMAL_COUNTER_RIGHT, COUNTER_TOP));
            textoContadorItemsAnimal.Size = gameScreen.ToScreen(new Size(ITEMS_ANIMAL_COUNTER_WIDTH, COUNTER_HEIGHT));
            textoContadorItemsAnimal.Text = ": 0";
            GameFonts.ApplyJungleFever(textoContadorItemsAnimal, FONT_SIZE, gameScreen);

            //Sprite para vidas
            spriteLife = new GameSprite();
            spriteLife.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_life.png");
            spriteLife.Position = new TGCVector2(width / 2 - ICON_SIZE / 2, ICON_TOP);

            //Contador de vidas del personaje
            textoContadorVidas = new TGCText2D();
            textoContadorVidas.Color = Color.White;
            textoContadorVidas.Align = TGCText2D.TextAlign.LEFT;
            textoContadorVidas.Position =
                gameScreen.ToScreen(new Point(width / 2 + ICON_SIZE / 2 + LIVES_COUNTER_GAP, COUNTER_TOP));
            textoContadorVidas.Size = gameScreen.ToScreen(new Size(LIVES_COUNTER_WIDTH, COUNTER_HEIGHT));
            textoContadorVidas.Text = ": 0";
            GameFonts.ApplyJungleFever(textoContadorVidas, FONT_SIZE, gameScreen);

            //Sprite para cuando se agarra una banana
            spriteBananaAgarrada = new GameSprite();
            spriteBananaAgarrada.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_banana_agarrada.png");
            spriteBananaAgarrada.Position = spriteContadorBananas.Position;
            spriteBananaAgarrada.Enabled = false;
            spriteVariasBananasAgarradas = new GameSprite();
            spriteVariasBananasAgarradas.Texture =
                TGCTexture.CreateTexture(device, hudPath + "hud_varias_bananas_agarradas.png");
            spriteVariasBananasAgarradas.Position = spriteContadorBananas.Position;
            spriteVariasBananasAgarradas.Enabled = false;

            //Interpolador banana agarrada
            interpoladorBananaAgarrada = new Position2dInterpolator();
            interpoladorBananaAgarrada.End = spriteContadorBananas.Position;
            interpoladorBananaAgarrada.Speed = BANANA_SPEED;
            interpoladorVariasBananasAgarradas = new Position2dInterpolator();
            interpoladorVariasBananasAgarradas.End = spriteContadorBananas.Position;
            interpoladorVariasBananasAgarradas.Speed = BANANA_SPEED;

            //Sprite para cuando se agarra una vida
            spriteLifeAgarrada = new GameSprite();
            spriteLifeAgarrada.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_life.png");
            spriteLifeAgarrada.Position = spriteLife.Position;
            spriteLifeAgarrada.Enabled = false;

            //Interpolador vida agarrada
            interpoladorLifeAgarrada = new Position2dInterpolator();
            interpoladorLifeAgarrada.End = spriteLife.Position;
            interpoladorLifeAgarrada.Speed = LIFE_SPEED;

            //Sprite para cuando se libera un item animal
            spriteItemAnimalLiberado = new GameSprite();
            spriteItemAnimalLiberado.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_items_animal.png");
            spriteItemAnimalLiberado.Position = spriteLife.Position;
            spriteItemAnimalLiberado.Enabled = false;

            //Interpolador vida agarrada
            interpoladorItemAnimalLiberado = new Position2dInterpolator();
            interpoladorItemAnimalLiberado.End = spriteItemAnimal.Position;
            interpoladorItemAnimalLiberado.Speed = ITEM_ANIMAL_SPEED;

            //Sprite de llave roja
            spriteLlaveRoja = new GameSprite();
            spriteLlaveRoja.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_llave_roja.png");
            spriteLlaveRoja.Position = new TGCVector2(width - KEYS_RIGHT, KEYS_TOP);

            //Sprite de llave verde
            spriteLlaveVerde = new GameSprite();
            spriteLlaveVerde.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_llave_verde.png");
            spriteLlaveVerde.Position = new TGCVector2(width - KEYS_RIGHT, KEYS_TOP + KEYS_SPACING);

            //Sprite de llave amarilla
            spriteLlaveAmarilla = new GameSprite();
            spriteLlaveAmarilla.Texture = TGCTexture.CreateTexture(device, hudPath + "hud_llave_amarilla.png");
            spriteLlaveAmarilla.Position = new TGCVector2(width - KEYS_RIGHT, KEYS_TOP + 2 * KEYS_SPACING);

            //Texto con el nombre del sector actual
            textoCurrentSectorName = new TGCText2D();
            textoCurrentSectorName.Color = Color.White;
            textoCurrentSectorName.Align = TGCText2D.TextAlign.LEFT;
            textoCurrentSectorName.Position =
                gameScreen.ToScreen(new Point(SECTOR_NAME_MARGIN, height - SECTOR_NAME_MARGIN));
            textoCurrentSectorName.Size = gameScreen.ToScreen(new Size(SECTOR_NAME_WIDTH, SECTOR_NAME_HEIGHT));
            textoCurrentSectorName.Text = ": 0";
            GameFonts.ApplyJungleFever(textoCurrentSectorName, FONT_SIZE, gameScreen);
        }

        /// <summary>
        ///     Actualizar estado de HUD
        /// </summary>
        public void update(float elapsedTime)
        {
            //Salir al menu
            var d3dInput = GameModel.instance.Input;
            if (d3dInput.keyPressed(Key.Escape))
            {
                GameModel.instance.currentGameMode = GameMode.Menu;
            }

            var mainCharacter = GameModel.instance.mainCharacter;

            //Contador de bananas
            textoContadorBananas.Text = ": " + mainCharacter.BananasAgarradas;

            //Bananas agarradas
            if (spriteBananaAgarrada.Enabled)
            {
                spriteBananaAgarrada.Position = interpoladorBananaAgarrada.update(elapsedTime);
                if (interpoladorBananaAgarrada.isEnd())
                {
                    spriteBananaAgarrada.Enabled = false;
                }
            }

            if (spriteVariasBananasAgarradas.Enabled)
            {
                spriteVariasBananasAgarradas.Position = interpoladorVariasBananasAgarradas.update(elapsedTime);
                if (interpoladorVariasBananasAgarradas.isEnd())
                {
                    spriteVariasBananasAgarradas.Enabled = false;
                }
            }

            //Vida agarrada
            if (spriteLifeAgarrada.Enabled)
            {
                spriteLifeAgarrada.Position = interpoladorLifeAgarrada.update(elapsedTime);
                if (interpoladorLifeAgarrada.isEnd())
                {
                    spriteLifeAgarrada.Enabled = false;
                }
            }

            //Item animal liberado
            if (spriteItemAnimalLiberado.Enabled)
            {
                spriteItemAnimalLiberado.Position = interpoladorItemAnimalLiberado.update(elapsedTime);
                if (interpoladorItemAnimalLiberado.isEnd())
                {
                    spriteItemAnimalLiberado.Enabled = false;
                }
            }

            //Contador de items animal liberados
            textoContadorItemsAnimal.Text = ": " + mainCharacter.ItemsAnimalLiberados + "/" +
                                            GameModel.instance.currentLevel.TotalItemsAnimal;

            //Vidas
            textoContadorVidas.Text = ": " + mainCharacter.Vidas;

            //Nombre de sector
            textoCurrentSectorName.Text = GameModel.instance.currentLevel.CurrentSector.DisplaySectorName;
        }

        /// <summary>
        ///     Dibujar HUD
        /// </summary>
        public void render(Device device)
        {
            //textos
            textoContadorBananas.Render();
            textoContadorItemsAnimal.Render();
            textoContadorVidas.Render();

            //Sprites
            drawer2D.BeginDrawSprite();

            //Dibujar las llaves agarradas
            var level = GameModel.instance.currentLevel;
            Llave llave;

            llave = level.getLlave(Llave.ColorType.ROJA);
            if (llave != null && llave.Agarrada)
            {
                drawer2D.DrawSprite(spriteLlaveRoja);
            }

            llave = level.getLlave(Llave.ColorType.AMARILLA);
            if (llave != null && llave.Agarrada)
            {
                drawer2D.DrawSprite(spriteLlaveAmarilla);
            }

            llave = level.getLlave(Llave.ColorType.VERDE);
            if (llave != null && llave.Agarrada)
            {
                drawer2D.DrawSprite(spriteLlaveVerde);
            }

            //Contadores de Bananas, vidas e items animal
            drawer2D.DrawSprite(spriteContadorBananas);
            drawer2D.DrawSprite(spriteLife);
            drawer2D.DrawSprite(spriteItemAnimal);

            //animacion de bananas agarradas
            drawer2D.DrawSprite(spriteBananaAgarrada);
            drawer2D.DrawSprite(spriteVariasBananasAgarradas);

            //animacion de vidas agarradas
            drawer2D.DrawSprite(spriteLifeAgarrada);

            //animacion de items animal liberados
            drawer2D.DrawSprite(spriteItemAnimalLiberado);

            //Nombre de sector actual
            textoCurrentSectorName.Render();

            drawer2D.EndDrawSprite();
        }

        /// <summary>
        ///     Cuando se intenta liberar un Item Animal sin tener su llave aun
        /// </summary>
        public void efectoFaltaLlaveParaLiberarItem(ItemAnimal item)
        {
        }

        /// <summary>
        ///     Cuando se libera satisfactoriamente un Item Animal
        /// </summary>
        public void efectoLiberarItem(ItemAnimal item)
        {
            spriteItemAnimalLiberado.Enabled = true;
            interpoladorItemAnimalLiberado.Init = SCREEN_CENTRAL_POS;
            interpoladorItemAnimalLiberado.reset();
        }

        /// <summary>
        ///     Efecto de agarrar una banana
        /// </summary>
        public void efectoAgarrarBanana()
        {
            spriteBananaAgarrada.Enabled = true;
            interpoladorBananaAgarrada.Init = SCREEN_CENTRAL_POS;
            interpoladorBananaAgarrada.reset();
        }

        /// <summary>
        ///     Efecto de agarrar muchas bananas juntas de una caja de bananas
        /// </summary>
        public void efectoAgarrarVariasBananas(int cantidadBananas)
        {
            spriteVariasBananasAgarradas.Enabled = true;
            interpoladorVariasBananasAgarradas.Init = SCREEN_CENTRAL_POS;
            interpoladorVariasBananasAgarradas.reset();
        }

        /// <summary>
        ///     Efecto de ganar una vida
        /// </summary>
        public void efectoGanarVida()
        {
            spriteLifeAgarrada.Enabled = true;
            interpoladorLifeAgarrada.Init = SCREEN_CENTRAL_POS;
            interpoladorLifeAgarrada.reset();
        }
    }
}
