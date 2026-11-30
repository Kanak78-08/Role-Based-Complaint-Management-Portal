using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace ComplaintManagement
{
    public class CaptchaHandler : IHttpHandler, IRequiresSessionState
    {
        private Random random = new Random();

        public void ProcessRequest(HttpContext context)
        {
            string code = GenerateCaptchaCode();
            context.Session["CaptchaCode"] = code;

            // Create larger bitmap for better quality
            int width = 180;
            int height = 60;

            using (Bitmap bitmap = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Enable high-quality rendering
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                    // Draw gradient background
                    using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, width, height),
                        Color.FromArgb(240, 240, 245),
                        Color.FromArgb(250, 250, 255),
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(bgBrush, 0, 0, width, height);
                    }

                    // Add noise/dots in background
                    AddNoise(g, width, height);

                    // Add random lines
                    AddRandomLines(g, width, height);

                    // Draw the CAPTCHA text with distortion
                    DrawCaptchaText(g, code, width, height);

                    // Add more noise on top
                    AddNoise(g, width, height, 20);
                }

                context.Response.ContentType = "image/png";
                context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                context.Response.Cache.SetNoStore();
                bitmap.Save(context.Response.OutputStream, ImageFormat.Png);
            }
        }

        private string GenerateCaptchaCode()
        {
            // Exclude confusing characters: 0, O, I, 1, l
            const string chars = "abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            return new string(Enumerable.Repeat(chars, 6).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void AddNoise(Graphics g, int width, int height, int count = 50)
        {
            for (int i = 0; i < count; i++)
            {
                int x = random.Next(width);
                int y = random.Next(height);
                Color noiseColor = Color.FromArgb(random.Next(100, 200), random.Next(100, 200), random.Next(100, 200));
                using (SolidBrush brush = new SolidBrush(noiseColor))
                {
                    g.FillEllipse(brush, x, y, 2, 2);
                }
            }
        }

        private void AddRandomLines(Graphics g, int width, int height)
        {
            for (int i = 0; i < 3; i++)
            {
                int x1 = random.Next(width);
                int y1 = random.Next(height);
                int x2 = random.Next(width);
                int y2 = random.Next(height);
                Color lineColor = Color.FromArgb(random.Next(150, 200), random.Next(150, 200), random.Next(150, 200));
                using (Pen pen = new Pen(lineColor, 1))
                {
                    g.DrawLine(pen, x1, y1, x2, y2);
                }
            }
        }

        private void DrawCaptchaText(Graphics g, string text, int width, int height)
        {
            int charWidth = width / (text.Length + 1);
            int fontSize = 28;
            string[] fontNames = { "Arial", "Verdana", "Times New Roman", "Courier New" };

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                
                // Random font selection
                string fontName = fontNames[random.Next(fontNames.Length)];
                FontStyle style = (random.Next(2) == 0) ? FontStyle.Bold : FontStyle.Bold | FontStyle.Italic;
                
                using (Font font = new Font(fontName, fontSize, style))
                {
                    // Random color for each character
                    Color textColor = Color.FromArgb(
                        random.Next(50, 100),
                        random.Next(50, 100),
                        random.Next(50, 100)
                    );

                    // Calculate position with slight random offset
                    float x = (i * charWidth) + random.Next(-5, 5) + 10;
                    float y = (height / 2) - (fontSize / 2) + random.Next(-8, 8);

                    // Create a matrix for rotation
                    using (Matrix matrix = new Matrix())
                    {
                        // Random rotation between -15 and 15 degrees
                        float angle = random.Next(-15, 16);
                        matrix.RotateAt(angle, new PointF(x + fontSize / 2, y + fontSize / 2));
                        g.Transform = matrix;

                        // Draw character with shadow effect
                        using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(30, Color.Black)))
                        {
                            g.DrawString(c.ToString(), font, shadowBrush, x + 1, y + 1);
                        }

                        using (SolidBrush textBrush = new SolidBrush(textColor))
                        {
                            g.DrawString(c.ToString(), font, textBrush, x, y);
                        }

                        // Reset transformation
                        g.ResetTransform();
                    }
                }
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}

