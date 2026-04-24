using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    internal class Hand //superclass for a hand, controls position, hitting and standing for any set amount
    {
        private static bool isDealerTurn = false;
        private protected Vector2 _position;
        private protected int _holdingCount;
        private protected int _points;
        private protected List<Card> _cards = new List<Card>();
        public bool IsDealerTurn { get { return isDealerTurn; } protected set { isDealerTurn = value; } }

        public bool Hit()
        {
            Card pulled = CardManager.PullCard();
            _cards.Add(pulled);
            return totalPoints() > 21;
            
        }
        public virtual void Stand()
        {
            isDealerTurn = true;
        }
        public void Clear()
        {
            isDealerTurn = false;
            _cards.Clear();
        }
        public int TotalPoints => totalPoints();
        private protected int totalPoints()
        {
            int total = 0;
            for (int i = 0; i < _cards.Count; i++)
            {
                total += _cards[i].CardValue;
            }
            return total;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                _cards[i].Draw(spriteBatch, _position + new Vector2(i * 40, 0));
            }
            spriteBatch.DrawString(TextureManager.Font, totalPoints() + "", _position - new Vector2(0, 40), Color.White);
        }
    }
    internal class Player : Hand //player subclass
    {
        public Player()
        {
            _position = new Vector2(0, 250);
        }
        public override void Stand()
        {
            IsDealerTurn = true;
        }
    }
    internal class Dealer : Hand //dealer subclass
    {
        public Dealer() //constructor
        {
            _position = new Vector2(0, 100);
        }
        public override void Stand() //modifier 
        {
            IsDealerTurn = false;
        }
        public string Logic(Player player)
        {
            int total = totalPoints();
            if (total <= 21)
            {
                if (total < 17)
                {
                    Hit();
                    return string.Empty;
                } else
                {
                    if (totalPoints() > player.TotalPoints)
                    {
                        Stand();
                        State.Reset = true;
                        return "Dealer Wins!";
                    }
                    else if (player.TotalPoints > totalPoints())
                    {
                        Stand();
                        State.Reset = true;
                        return "Player Wins!";
                    }
                    else
                    {
                        Stand();
                        State.Reset = true;
                        return "Game Draw!";
                    }
                }

                
            } else
            {
                Stand();
                State.Reset = true;
                return "Dealer Bust!";
            }
        }

    }
}
