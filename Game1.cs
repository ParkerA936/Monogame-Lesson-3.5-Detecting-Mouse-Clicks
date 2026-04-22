using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame_Lesson_3._5___Detecting_Mouse_Clicks
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        MouseState mouseState;
        MouseState prevMouseState;

        Texture2D quitTexture;
        Rectangle quitRect;
        Color quitColor;

        Rectangle cursorRect;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            quitRect = new Rectangle(10, 10, 200, 80);
            quitColor = Color.White;
            base.Initialize();
            cursorRect = new Rectangle(0, 0, 35, 35);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            quitTexture = Content.Load<Texture2D>("QuitButton");
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {

            prevMouseState = mouseState;
            mouseState = Mouse.GetState();
            cursorRect.Location = mouseState.Position;

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (quitRect.Contains(mouseState.Position))
                quitColor = Color.Green;
            else
                quitColor = Color.White;

            //TODO: Add your update logic here
            if (mouseState.LeftButton == ButtonState.Pressed &&
                prevMouseState.LeftButton == ButtonState.Released)
            {
                if (quitRect.Contains(mouseState.Position))
                    Exit();

            }
            //if (mouseState.LeftButton == ButtonState.Pressed)
            //        if (quitRect.Contains(mouseState.Position))
            //            Exit();
    
                // TODO: Add your update logic here

                base.Update(gameTime);
            }
        //}

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            _spriteBatch.Draw(quitTexture, quitRect, quitColor);
            _spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
