using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BlackJack
{
    internal static class CardManager // basic manager class for cards
    {
        private static List<Card> _cards = new List<Card>();
        private static List<Card> _playedCards = new List<Card>();
        private static Random _rng = new Random();
        
        private static void RemoveCard(Card pulledCard) //moves cards to the played list
        {
            _playedCards.Add(pulledCard);
            _playedCards.Remove(pulledCard);
        }
        public static Card PullCard() //pulls a card out of the created cards
        {
            Card pulledCard = _cards[_rng.Next(0, _cards.Count)];
            RemoveCard(pulledCard);
            return pulledCard;
        }
        public static void ResetDeck() //moves all cards back into unplayed
        {
            _cards.AddRange(_playedCards);
        }
        public static void PopulateDeck() //creates a deck with 56 cards of all types
        {
            CardSuit suit;
            for (int i = 0; i < 4; i++)
            {
                switch (i)
                {
                    case 0:
                        suit = CardSuit.Clubs;
                        break;
                    case 1:
                        suit = CardSuit.Diamonds;
                        break;
                    case 2:
                        suit = CardSuit.Hearts;
                        break;
                    case 3:
                        suit = CardSuit.Spades;
                        break;
                    default:
                        throw new Exception("What");
                }
                for (int j = 1; j < 14; j++)
                {
                    switch (j)
                    {
                        case 1:
                            _cards.Add(new Ace(suit));
                            break;
                        case 11:
                            _cards.Add(new FaceCard(suit, CardType.Jack));
                            break;
                        case 12:
                            _cards.Add(new FaceCard(suit, CardType.Queen));
                            break;
                        case 13:
                            _cards.Add(new FaceCard(suit, CardType.King));
                            break;
                        default:
                            _cards.Add(new BaseCard(suit, j));
                            break;
                    }
                }
            }
        }

    }
}
