using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    internal class Card //superclass for all card varients
    {
        private protected CardType _type;
        private protected CardSuit _suit;
        private protected Vector2 _position;
        private bool _isDown;

        private static Color[] _suitColors = [Color.Red, Color.Red, Color.Black, Color.Black];

        public Card(CardType type, CardSuit suit)
        {
            _type = type;
            _suit = suit;
            _isDown = true;
        }

        public virtual int CardValue { get { return (int)_type; } }
        public CardSuit Suit { get { return _suit; } }
        public virtual void Draw(SpriteBatch spriteBatch, Vector2 basePosition) //standard draw for each card 
        {
            Rectangle numCut = new Rectangle(new Point(((CardValue - 1) * 8), 0), new Point(8, 8));
            Rectangle suitCut = new Rectangle(new Point(((int)_suit) * 16, 0), new Point(16, 16));
            spriteBatch.Draw(TextureManager.Cardback, basePosition + _position, null, Color.White, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0);
            spriteBatch.Draw(TextureManager.CardValues, basePosition + _position + new Vector2(5, 5), numCut, _suitColors[(int)_suit], 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 1);
            spriteBatch.Draw(TextureManager.CardValues, basePosition + _position + new Vector2(55, 80), numCut, _suitColors[(int)_suit], 0f, Vector2.Zero, 1.5f, SpriteEffects.FlipVertically, 1);
            spriteBatch.Draw(TextureManager.CardSuits, basePosition + _position + new Vector2(25, 30), suitCut, _suitColors[(int)_suit], 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 1);
        }
    }
    
    internal class Ace : Card //subclass for ace cards
    {
        public Ace(CardSuit suit) : base(CardType.Ace, suit)
        {
            
        }
        public override int CardValue => 1;
        public override void Draw(SpriteBatch spriteBatch, Vector2 basePosition) //for any custom drawing
        {
            base.Draw(spriteBatch, basePosition);
        }
    }
    internal class BaseCard : Card //subclass for base cards that have a value from 2-10
    {
        private int _value;
        public BaseCard(CardSuit suit, int value) : base(CardType.Number, suit)
        {
            _value = value;
        }
        public override int CardValue => _value;
        public override void Draw(SpriteBatch spriteBatch, Vector2 basePosition) //for any custom drawing
        {
            base.Draw(spriteBatch, basePosition);
        }
    }
    internal class FaceCard : Card //subclass for cards such as kings & queens
    {
        public FaceCard(CardSuit suit, CardType type) : base(type, suit)
        {

        }
        public override int CardValue => 10 + ((int)_type + 1);
        public override void Draw(SpriteBatch spriteBatch, Vector2 basePosition) //for any custom drawing
        {
            base.Draw(spriteBatch, basePosition);
        }
    }

    public enum CardType : int //represents the "type" of said card
    {
        Jack,
        Queen,
        King,
        Ace,
        Number
    }
    public enum CardSuit : int //represents suit of said card
    {
        Clubs, //red
        Diamonds, //red
        Hearts, //black
        Spades //black
    }
}
