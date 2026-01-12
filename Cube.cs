using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace _3DGame
{
    public class Cube : ITransform
    {
        //Geometric info
        public Model model;

        public Texture2D texture;

        public Vector3 position { get { return _position; } set { _position = value; } }
        private Vector3 _position;

        public Cube(Vector3 inPos, ContentManager Content)
        {
            position = inPos;
            model = Content.Load<Model>("MonoCube");

            texture = Content.Load<Texture2D>("grass");
        }

    }
}
