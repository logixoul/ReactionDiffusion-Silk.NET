using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReactionDiffusion_Silk.NET.OpenGLWrappers
{
    internal class Painter
    {
        private GraphicsContext _context;
        public Painter(GraphicsContext context)
        {
            _context = context;
        }

        public unsafe void DrawRect()
        {
            _context.RectVao.Bind();
            _context.Gl.DrawElements(PrimitiveType.Triangles, (uint)GraphicsContext.RectIndices.Length, DrawElementsType.UnsignedInt, null);
        }
    }
}
