using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace _3DGame
{
    public class Billboard : ITransform
    {
        public Texture2D texture;

        public Vector3 position { get { return _position; } set { _position = value; } }
        private Vector3 _position;

        public VertexPositionColorTexture[] quad = new VertexPositionColorTexture[4];
        public short[] indices = new short[6];

        public float scale = 2.0f;

        public Billboard(Vector3 inPos, ContentManager Content, string textureName)
        {
            position = inPos;

            quad[0] = new VertexPositionColorTexture(new Vector3(0, 0, 0f), Color.White, new Vector2(1f, 1f));
            quad[1] = new VertexPositionColorTexture(new Vector3(0, 1, 0f), Color.White, new Vector2(1f, 0f));
            quad[2] = new VertexPositionColorTexture(new Vector3(1, 0, 0f), Color.White, new Vector2(0f, 1f));
            quad[3] = new VertexPositionColorTexture(new Vector3(1, 1, 0f), Color.White, new Vector2(0f, 0f));

            indices[0] = 0; indices[1] = 1; indices[2] = 2;
            indices[3] = 1; indices[4] = 3; indices[5] = 2;

            texture = Content.Load<Texture2D>(textureName);
        }
    }
}
