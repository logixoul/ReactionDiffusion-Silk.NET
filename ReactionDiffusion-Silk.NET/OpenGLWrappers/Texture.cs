using Silk.NET.Core.Native;
using Silk.NET.OpenGL;
using StbImageSharp;
using System;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ReactionDiffusion_Silk.NET.OpenGLWrappers
{
    public class Texture : IDisposable
    {
        private uint _handle;
        private GL _gl;

        public unsafe Texture(GL gl, string path)
        {
            Initialize(gl);
            
            // Load the image from memory.
            ImageResult result = ImageResult.FromMemory(File.ReadAllBytes(path), ColorComponents.RedGreenBlueAlpha);

            UploadData(result.Data.AsSpan(), (uint)result.Width, (uint)result.Height, InternalFormat.Rgba, PixelFormat.Rgba, PixelType.UnsignedByte);

            SetParameters();
        }

        public unsafe Texture(GL gl, Span<byte> data, uint width, uint height)
        {
            Initialize(gl);

            UploadData(data, width, height, InternalFormat.Rgba, PixelFormat.Rgba, PixelType.UnsignedByte);
        }

        public unsafe Texture(GL gl, Span<float> data, uint width, uint height)
        {
            Initialize(gl);

            UploadData(data, width, height, InternalFormat.R16f, PixelFormat.Red, PixelType.Float);
        }

        private void Initialize(GL gl)
        {
            //Saving the gl instance.
            _gl = gl;

            //Generating the opengl handle;
            _handle = _gl.GenTexture();
        }

        private unsafe void UploadData<T>(Span<T> data, uint width, uint height, InternalFormat internalFormat, PixelFormat pixelFormat, PixelType pixelType)
        {
            Bind();

            fixed (void* ptr = &data[0])
            {
                _gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba, width, height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, ptr);
            }
        }

        private void SetParameters()
        {
            //Setting some texture perameters so the texture behaves as expected.
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int) GLEnum.ClampToEdge);
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int) GLEnum.ClampToEdge);
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int) GLEnum.LinearMipmapLinear);
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int) GLEnum.Linear);
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureBaseLevel, 0);
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMaxLevel, 8);
            
            //Generating mipmaps.
            _gl.GenerateMipmap(TextureTarget.Texture2D);
        }

        public void Bind(TextureUnit textureSlot = TextureUnit.Texture0)
        {
            //When we bind a texture we can choose which textureslot we can bind it to.
            _gl.ActiveTexture(textureSlot);
            _gl.BindTexture(TextureTarget.Texture2D, _handle);
        }

        public void Dispose()
        {
            //In order to dispose we need to delete the opengl handle for the texure.
            _gl.DeleteTexture(_handle);
        }
    }
}
