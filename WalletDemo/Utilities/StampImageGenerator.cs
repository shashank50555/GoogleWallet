//using System.Drawing;
//using System.Drawing.Drawing2D;
//using System.Drawing.Imaging;

//public class StampImageGenerator
//{
//    public static void GenerateAll(string outputFolder)
//    {
//        Directory.CreateDirectory(outputFolder);

//        for (int i = 0; i <= 10; i++)
//        {
//            GenerateStampImage(i, outputFolder);
//        }
//    }

//    private static void GenerateStampImage(int filledCount, string folder)
//    {
//        int width = 1125;
//        int height = 375;

//        using Bitmap bmp = new Bitmap(width, height);
//        using Graphics g = Graphics.FromImage(bmp);

//        g.SmoothingMode = SmoothingMode.AntiAlias;

//        // Background (Brown theme)
//        g.Clear(Color.FromArgb(101, 67, 33));

//        int circleSize = 120;
//        int spacing = 20;
//        int totalWidth = (circleSize * 10) + (spacing * 9);
//        int startX = (width - totalWidth) / 2;
//        int y = 80;

//        for (int i = 0; i < 10; i++)
//        {
//            int x = startX + i * (circleSize + spacing);

//            Rectangle rect = new Rectangle(x, y, circleSize, circleSize);

//            if (i < filledCount)
//            {
//                g.FillEllipse(Brushes.Gold, rect);
//            }
//            else
//            {
//                g.FillEllipse(Brushes.White, rect);
//            }

//            g.DrawEllipse(new Pen(Color.Black, 3), rect);
//        }

//        // Add progress text
//        string text = filledCount < 10
//            ? $"{filledCount} / 10 Stamps"
//            : "FREE ATV RIDE UNLOCKED!";

//        using Font font = new Font("Arial", 40, FontStyle.Bold);
//        SizeF textSize = g.MeasureString(text, font);

//        g.DrawString(
//            text,
//            font,
//            Brushes.White,
//            (width - textSize.Width) / 2,
//            240);

//        string path = Path.Combine(folder, $"{filledCount}.png");
//        bmp.Save(path, ImageFormat.Png);
//    }
//}