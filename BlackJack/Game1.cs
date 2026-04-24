using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BlackJack
{
    public static class State
    {
        public static bool Reset { get; set; } = false;
    }
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Matrix _scale;

        private Player _player;
        private Dealer _dealer;

        private string _endText = "Your Turn";

        private bool _playersTurn = true;
        private bool _hToggle = false;
        private bool _sToggle = false;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            this.Window.AllowUserResizing = true;
            this.Window.Title = "Almost BlackJack";
            _graphics.ApplyChanges();
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _scale = Matrix.CreateScale(1f);
            CardManager.PopulateDeck(); //creates a full deck of cards to be pulled from
            _player = new(); //player 
            _dealer = new(); //dealer 

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            TextureManager.LoadTextures(Content); //load all used textures and fonts

            _dealer.Hit();

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
           
            if (!_dealer.IsDealerTurn && !State.Reset) //check if it is the players turn or dealers
            {
                 // bool spaceDown = Keyboard.GetState().IsKeyDown(Keys.Space);
                bool hDown = Keyboard.GetState().IsKeyDown(Keys.H);
                bool sDown = Keyboard.GetState().IsKeyDown(Keys.S);
                if (hDown && !_hToggle) // hit key check
                {
                    if (_player.Hit()) { 
                        State.Reset = true;
                        _endText = "You Busted!";
                    }
                    _hToggle = true;
                }
                else if (!hDown)
                {
                    _hToggle = false;
                }
                if (sDown) //standing key check
                {
                    _player.Stand();
                    _endText = "Dealers Turn";
                }
            } else if (!State.Reset)
            {               
                _endText = _dealer.Logic(_player);
            } else if (State.Reset)
            {
                bool rDown = Keyboard.GetState().IsKeyDown(Keys.R);
                if (rDown)
                {
                    _player.Clear();
                    _dealer.Clear();
                    _endText = string.Empty;
                    State.Reset = false;
                    _dealer.Hit();
                }
            }


                // TODO: Add your update logic here
                base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(SpriteSortMode.Deferred, transformMatrix: _scale);
            _player.Draw(_spriteBatch); //draw players deck
            _dealer.Draw(_spriteBatch); //draw dealers deck
            _spriteBatch.DrawString(TextureManager.Font, "'S' Stand | 'H' Hit | 'R' Reset", new Vector2(50, 10), Color.White); //draw keybind text
            _spriteBatch.DrawString(TextureManager.Font, _endText, new Vector2(50, 35), Color.White); //draw outcome text
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
