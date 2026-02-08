using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReactionDiffusion_Silk.NET.OpenGLWrappers
{
    internal class GraphicsContext : IDisposable
    {
        internal GL Gl { get; private set; }
        private BufferObject<float> RectVbo;
        private BufferObject<uint> RectEbo;
        internal VertexArrayObject<float, uint> RectVao { get; private set; }

        private static readonly float[] RectVertices =
        {
            //X    Y      Z     S    T
             0.5f,  0.5f, 0.0f, 1.0f, 0.0f,
             0.5f, -0.5f, 0.0f, 1.0f, 1.0f,
            -0.5f, -0.5f, 0.0f, 0.0f, 1.0f,
            -0.5f,  0.5f, 0.5f, 0.0f, 0.0f
        };

        // todo private
        public static readonly uint[] RectIndices =
        {
            0, 1, 3,
            1, 2, 3
        };

        public GraphicsContext(GL gl)
        {
            Gl = gl;

            RectEbo = new BufferObject<uint>(Gl, RectIndices, BufferTargetARB.ElementArrayBuffer);
            RectVbo = new BufferObject<float>(Gl, RectVertices, BufferTargetARB.ArrayBuffer);
            RectVao = new VertexArrayObject<float, uint>(Gl, RectVbo, RectEbo);

            //Telling the VAO object how to lay out the attribute pointers
            RectVao.VertexAttributePointer(0, 3, VertexAttribPointerType.Float, 5, 0);
            RectVao.VertexAttributePointer(1, 2, VertexAttribPointerType.Float, 5, 3);
        }

        public void Dispose()
        {
            RectVbo.Dispose();
            RectEbo.Dispose();
            RectVao.Dispose();
        }
    }
}
