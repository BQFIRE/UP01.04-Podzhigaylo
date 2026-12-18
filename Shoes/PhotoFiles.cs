using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP01.Shoes
{
    internal static class PhotoFiles
    {
        private static readonly string ImageDirectory =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

        internal static BitmapSource Load(string relativePath)
        {
            try
            {
                var path = Resolve(relativePath);
                if (path != null && File.Exists(path))
                {
                    return Read(path);
                }
            }
            catch (Exception exception) when (exception is IOException || exception is NotSupportedException
                || exception is UnauthorizedAccessException || exception is FormatException)
            {
                Trace.TraceWarning("Ошибка чтения фотографии: {0}", exception.Message);
            }
            return Read(Path.Combine(ImageDirectory, "picture.png"));
        }

        /// <summary>Читает фотографию и уменьшает её до 300 × 200 с сохранением пропорций.</summary>
        internal static BitmapSource ReadForUpload(string path)
        {
            var image = Read(path);
            var ratio = Math.Min(1, Math.Min(300.0 / image.PixelWidth, 200.0 / image.PixelHeight));
            return ratio < 1 ? new TransformedBitmap(image, new ScaleTransform(ratio, ratio)) : image;
        }

        internal static string Save(BitmapSource image)
        {
            var relativePath = "images/uploads/" + Guid.NewGuid().ToString("N") + ".jpg";
            var path = Resolve(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            try
            {
                using (var stream = File.Open(path, FileMode.CreateNew, FileAccess.Write))
                {
                    var encoder = new JpegBitmapEncoder { QualityLevel = 85 };
                    encoder.Frames.Add(BitmapFrame.Create(image));
                    encoder.Save(stream);
                }
            }
            catch
            {
                TryDelete(relativePath);
                throw;
            }
            return relativePath;
        }

        internal static void TryDelete(string relativePath)
        {
            var path = Resolve(relativePath);
            if (path == null || string.Equals(Path.GetFileName(path), "picture.png", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            try
            {
                File.Delete(path);
            }
            catch (IOException exception)
            {
                Trace.TraceWarning("Ошибка удаления фотографии: {0}", exception.Message);
            }
            catch (UnauthorizedAccessException exception)
            {
                Trace.TraceWarning("Ошибка удаления фотографии: {0}", exception.Message);
            }
        }

        private static string Resolve(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return null;
            }
            var normalized = relativePath.Replace('/', '\\').TrimStart('\\');
            var path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalized));
            return path.StartsWith(ImageDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                ? path : null;
        }

        private static BitmapSource Read(string path)
        {
            using (var stream = File.OpenRead(path))
            {
                return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
        }
    }
}
