using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    internal static class TextureManager
    {
        public static Texture2D Cardback;
        public static Texture2D CardValues;
        public static Texture2D CardSuits;

        public static SpriteFont Font;
        public static void LoadTextures(ContentManager content)
        {
            Cardback = content.Load<Texture2D>("CardBack");
            CardValues = content.Load<Texture2D>("CardValues");
            CardSuits = content.Load<Texture2D>("CardSuits");

            Font = content.Load<SpriteFont>("Text");
        }
    }
}
