using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace _3DGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        //Camera
        Vector3 camTarget = Vector3.Forward;
        Vector3 camPosition;
        Matrix projectionMatrix;
        Matrix viewMatrix;

        bool moved = false;
        int movementSize = 2;

        List<Cube> cubes = new List<Cube>();
        List<Billboard> billboards = new List<Billboard>();

        //BasicEffect for rendering
        BasicEffect basicEffect;

        //Geometric info
        VertexPositionColor[] triangleVertices;
        VertexBuffer vertexBuffer;
        float rotY;

        //Orbit
        bool orbit = false;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            GraphicsDevice.DiscardColor = Color.Transparent;
        }

        protected override void Initialize()
        {
            base.Initialize();

            graphics.PreferredBackBufferWidth = 1920;
            graphics.PreferredBackBufferHeight = 1080;
            graphics.ApplyChanges();

            //Setup Camera
            camPosition = new Vector3(1f, 0f, 0f);
            projectionMatrix = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(90f), GraphicsDevice.DisplayMode.AspectRatio, 1f, 1000f);
            viewMatrix = Matrix.CreateLookAt(camPosition, camTarget, new Vector3(0f, 1f, 0f));// Y up
            camTarget = Vector3.Forward;

            for (int x = -10; x < 10; x+=2)
            {
                for (int z = -10; z <= 10; z+=2)
                {
                    cubes.Add(new Cube(new Vector3(x, -3, z), Content));
                }
                cubes.Add(new Cube(new Vector3(x, -1, -10), Content));
                cubes.Add(new Cube(new Vector3(x, -1, 10), Content));
            }
            for (int z = -10; z <= 10; z += 2)
            {
                cubes.Add(new Cube(new Vector3(-11, -1, z), Content));
                cubes.Add(new Cube(new Vector3(10, -1, z), Content));
            }

            //BasicEffect
            basicEffect = new BasicEffect(GraphicsDevice);
            basicEffect.Alpha = 1f;


            basicEffect.LightingEnabled = false;

            billboards.Add(new Billboard(new Vector3(0, -2, -5), Content, "skeleton"));
            billboards.Add(new Billboard(new Vector3(3, -2, -3), Content, "skeleton"));

            billboards.Add(new Billboard(new Vector3(5, -2, -7), Content, "tree") { scale = 4.0f });
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            rotY += deltaTime * 10;

            if (Keyboard.GetState().IsKeyDown(Keys.Left))
            {
                if (!moved)
                {
                    if(camTarget == Vector3.Forward)
                    {
                        camTarget = Vector3.Left;
                    }
                    else if (camTarget == Vector3.Left)
                    {
                        camTarget = Vector3.Backward;
                    }
                    else if (camTarget == Vector3.Backward)
                    {
                        camTarget = Vector3.Right;
                    }
                    else if (camTarget == Vector3.Right)
                    {
                        camTarget = Vector3.Forward;
                    }
                    moved = true;
                }
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.Right))
            {
                if (!moved)
                {
                    if (camTarget == Vector3.Forward)
                    {
                        camTarget = Vector3.Right;
                    }
                    else if (camTarget == Vector3.Left)
                    {
                        camTarget = Vector3.Forward;
                    }
                    else if (camTarget == Vector3.Backward)
                    {
                        camTarget = Vector3.Left;
                    }
                    else if (camTarget == Vector3.Right)
                    {
                        camTarget = Vector3.Backward;
                    }
                    moved = true;
                }
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.A))
            {
                if (!moved)
                {
                    camPosition.Y -= 1f;
                    camTarget.Y -= 1f;
                    moved = true;
                }
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.Z))
            {
                if(!moved)
                {
                    camPosition.Y += 1f;
                    camTarget.Y += 1f;
                    moved = true;
                }
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.Down))
            {
                if (!moved)
                {
                    camPosition -= camTarget * movementSize;
                    moved = true;
                }
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.Up))
            {
                if (!moved)
                {
                    camPosition += camTarget * movementSize;
                    moved = true;
                }
            }
            else
            {
                moved = false;
            }

            viewMatrix = Matrix.CreateLookAt(camPosition, camPosition + camTarget, Vector3.Up);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            GraphicsDevice.SetVertexBuffer(vertexBuffer);

            foreach (Cube c in cubes)
            {
                foreach (ModelMesh mesh in c.model.Meshes)
                {
                    foreach (BasicEffect effect in mesh.Effects)
                    {
                        //effect.EnableDefaultLighting();
                        effect.AmbientLightColor = new Vector3(1f, 0, 0);
                        effect.View = viewMatrix;
                        effect.World = Matrix.CreateWorld(c.position, Vector3.Forward, Vector3.Up);
                        effect.Projection = projectionMatrix;
                        effect.Texture = c.texture;
                    }
                    mesh.Draw();
                }
            }
            
            foreach (Billboard b in billboards)
            {
                basicEffect.World = Matrix.Identity;
                basicEffect.World *= Matrix.CreateScale(b.scale);
                Vector3 tempPos = b.position;
                tempPos.Y = 0;
                Vector3 tempCamPos = camPosition;
                tempCamPos.Y = 0;
                Vector3 directionVector = Vector3.Normalize(tempPos - tempCamPos);
                Matrix lookAt = Matrix.CreateWorld(b.position, directionVector, Vector3.Up);
                basicEffect.World *= lookAt;
                basicEffect.View = viewMatrix;
                basicEffect.Projection = projectionMatrix;
                basicEffect.TextureEnabled = true;
                GraphicsDevice.BlendState = BlendState.AlphaBlend;
                basicEffect.Texture = b.texture;

                foreach (EffectPass pass in basicEffect.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    GraphicsDevice.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, b.quad, 0, 4, b.indices, 0, 2);
                }
            }

            base.Draw(gameTime);
        }
    }
}
