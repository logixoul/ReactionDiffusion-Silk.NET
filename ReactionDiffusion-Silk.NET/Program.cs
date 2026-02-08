using Silk.NET.Input;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using System;
using Silk.NET.Maths;
using ReactionDiffusion_Silk.NET.OpenGLWrappers;
using Texture = ReactionDiffusion_Silk.NET.OpenGLWrappers.Texture;
using Shader = ReactionDiffusion_Silk.NET.OpenGLWrappers.Shader;

namespace ReactionDiffusion_Silk.NET
{
    class Program
    {
        private static IWindow window;
        private static GL Gl;
        private static GraphicsContext GraphicsContext;

        //Our new abstracted objects, here we specify what the types are.
        
        public static Texture Texture;
        private static Shader Shader;

        private static void Main(string[] args)
        {
            var options = WindowOptions.Default;
            options.Size = new Vector2D<int>(800, 600);
            options.Title = "LearnOpenGL with Silk.NET";
            window = Window.Create(options);

            window.Load += OnLoad;
            window.Render += OnRender;
            window.FramebufferResize += OnFramebufferResize;
            window.Closing += OnClose;

            window.Run();

            window.Dispose();
        }


        private static void OnLoad()
        {
            IInputContext input = window.CreateInput();
            for (int i = 0; i < input.Keyboards.Count; i++)
            {
                input.Keyboards[i].KeyDown += KeyDown;
            }

            Gl = GL.GetApi(window);
            GraphicsContext = new GraphicsContext(Gl);

            //Instantiating our new abstractions

            Shader = new Shader(Gl, "shader.vert", "shader.frag");
            
            Texture = new Texture(Gl, "silk.png");
        }

        private static unsafe void OnRender(double obj)
        {
            Gl.Clear((uint) ClearBufferMask.ColorBufferBit);

            //Binding and using our VAO and shader.
            Shader.Use();

            Texture.Bind(TextureUnit.Texture0);
            
            //Setting a uniform.
            Shader.SetUniform("uTexture", 0);
            var painter = new Painter(GraphicsContext);
            painter.DrawRect();
        }

        private static void OnFramebufferResize(Vector2D<int> newSize)
        {
            Gl.Viewport(newSize);
        }

        private static void OnClose()
        {
            //Remember to dispose all the instances.
            GraphicsContext.Dispose();
            Shader.Dispose();
            Texture.Dispose();
        }

        private static void KeyDown(IKeyboard arg1, Key arg2, int arg3)
        {
            if (arg2 == Key.Escape)
            {
                window.Close();
            }
        }
    }
}
