using System.Drawing;
using System.Drawing.Imaging;

var filePath = "C://Users/User/Downloads/IMG_20260623_233951.jpg";
var bitmapFile = "output.bmp";

Dictionary<int, int> DarkPoints = new();
int width = 0;
int height = 0;
DarkPoints.Clear();
using (Bitmap bp = new Bitmap(filePath))
{
    width = bp.Width;
    height = bp.Height;

    for(int a = 0; a < width; a++)
    {
        for(int b = 0; b < height; b++)
        {
            var pixel = bp.GetPixel(a, b);
            if(pixel.B < 100 && pixel.G < 100 && pixel.R < 100 && pixel.GetSaturation() < 0.2)
            {
                if (!DarkPoints.ContainsKey(a))
                { 
                    DarkPoints.Add(a, b);
                }
            }
        }
    }

    foreach (var point in DarkPoints)
    {
        Console.Write(point.Key + ":" + point.Value);
    }

    //bp.Save(bitmapFile, System.Drawing.Imaging.ImageFormat.Bmp);
}

using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
{
    // 3. Create a Graphics object to draw on the bitmap
    using (Graphics graphics = Graphics.FromImage(bitmap))
    {
        // Clear the canvas with a solid background color
        graphics.Clear(Color.White);

        // Define points to draw

        Point[] points = new Point[DarkPoints.Count];

        int pointCount = 0;

        foreach(var point in DarkPoints) {
            points[pointCount] = new Point(point.Key, point.Value);
            pointCount++;      
        }

        // 4. Draw the points
        // Option A: Use FillRectangle for highly visible, larger dots
        using (Brush brush = new SolidBrush(Color.Black))
        {
            int dotSize = 8;
            foreach (Point point in points)
            {
                // Center the dot on the coordinate
                graphics.FillRectangle(brush, point.X - (dotSize / 2), point.Y - (dotSize / 2), dotSize, dotSize);
            }
        }

        // Option B: Alternative for single-pixel precision
        // bitmap.SetPixel(400, 300, Color.Blue);
    }

    // 5. Save the generated image
    string outputPath = "output_points.png";
    bitmap.Save(outputPath, ImageFormat.Png);
    Console.WriteLine($"Bitmap successfully saved to {outputPath}");

}


