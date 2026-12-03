using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;

namespace bs_obfuscator
{
    public class AnimatedManulBG : IDisposable
    {
        private Control targetControl;
        private readonly Timer animTimer = new Timer();

        private float timeStep = 0.0f;
        private bool disposed = false;
        private bool isPaused = false;

        private const int Cols = 120;
        private const int Rows = 90;

        private class NetNode
        {
            public float X;
            public float Y;
            public float VX;
            public float VY;
        }

        private readonly List<NetNode> nodes = new List<NetNode>(MaxNodes);
        private const int MaxNodes = 45;

        private PointF targetMouse = new PointF(0, 0);
        private PointF currentWaveMouse = new PointF(0, 0);
        private PointF currentNetworkMouse = new PointF(0, 0);

        // Prekalkulowane tablice trygonometryczne (eliminują 21 600 wywołań Sin/Cos na klatkę -> tylko 210!)
        private readonly float[] sinTableX = new float[Cols];
        private readonly float[] cosTableZ = new float[Rows];

        // Zbuforowane pędzle i pióra (ZERO alokacji GDI+ i Garbage Collectora w pętli renderującej)
        private readonly SolidBrush[] alphaBrushes = new SolidBrush[256];
        private readonly Pen[] alphaPens = new Pen[64];
        private SolidBrush nodeBrush;
        private readonly Color bgClearColor = Color.FromArgb(6, 6, 7);

        // Offscreen Backbuffer - scena rysowana jest TYLKO RAZ na tick timera,
        // a przezroczyste kontrolki Guna2 kopiują gotową bitmapę w 0.1ms zamiast przeliczać 10 800 punktów 6 razy na klatkę!
        private Bitmap backBuffer;
        private Graphics bufferGraphics;

        // Utrzymywanie instancji przy życiu
        private static readonly Dictionary<Control, AnimatedManulBG> attached = new Dictionary<Control, AnimatedManulBG>();

        public AnimatedManulBG(Control ctrl)
        {
            if (ctrl == null) throw new ArgumentNullException(nameof(ctrl));

            targetControl = ctrl;

            EnableDoubleBuffering(ctrl);
            InitGdiCache();

            ctrl.BackColor = bgClearColor;

            ctrl.MouseMove += targetControl_MouseMove;
            ctrl.Paint += targetControl_Paint;
            ctrl.Resize += targetControl_Resize;
            ctrl.Disposed += targetControl_Disposed;

            InitNodes();
            EnsureBackBuffer();
            RenderFrameToBuffer();

            // 16ms = stabilne ~60 FPS bez dławienia głównego wątku UI
            animTimer.Interval = 16;
            animTimer.Tick += animTimer_Tick;
            animTimer.Start();
        }

        public static void Attach(Control ctrl)
        {
            if (ctrl == null || ctrl.IsDisposed) return;

            if (attached.ContainsKey(ctrl))
            {
                attached[ctrl].Dispose();
            }

            AnimatedManulBG bg = new AnimatedManulBG(ctrl);
            attached[ctrl] = bg;
        }

        public static void SetPaused(Control ctrl, bool paused)
        {
            if (ctrl != null && attached.TryGetValue(ctrl, out var bg) && !bg.disposed)
            {
                bg.isPaused = paused;
            }
        }

        public static Bitmap GetBackBufferSnapshot(Control ctrl)
        {
            if (ctrl != null && attached.TryGetValue(ctrl, out var bg) && !bg.disposed && bg.backBuffer != null)
            {
                try { return (Bitmap)bg.backBuffer.Clone(); } catch { }
            }
            return null;
        }

        private void InitGdiCache()
        {
            for (int a = 0; a < 256; a++)
            {
                alphaBrushes[a] = new SolidBrush(Color.FromArgb(a, 115, 140, 60));
            }
            for (int a = 0; a < 64; a++)
            {
                alphaPens[a] = new Pen(Color.FromArgb(a, 115, 140, 60), 1.0f);
            }
            nodeBrush = new SolidBrush(Color.FromArgb(70, 115, 140, 60));
        }

        private void EnableDoubleBuffering(Control ctrl)
        {
            PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic
            );

            if (prop != null)
            {
                prop.SetValue(ctrl, true, null);
            }
        }

        private void EnsureBackBuffer()
        {
            if (disposed || targetControl == null || targetControl.IsDisposed) return;

            int w = targetControl.ClientSize.Width;
            int h = targetControl.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            if (backBuffer != null && backBuffer.Width == w && backBuffer.Height == h)
            {
                return;
            }

            if (bufferGraphics != null)
            {
                bufferGraphics.Dispose();
                bufferGraphics = null;
            }
            if (backBuffer != null)
            {
                backBuffer.Dispose();
                backBuffer = null;
            }

            backBuffer = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            bufferGraphics = Graphics.FromImage(backBuffer);
            bufferGraphics.CompositingMode = CompositingMode.SourceOver;
            bufferGraphics.CompositingQuality = CompositingQuality.HighSpeed;
            bufferGraphics.InterpolationMode = InterpolationMode.Low;
        }

        private void InitNodes()
        {
            nodes.Clear();

            int w = Math.Max(200, targetControl.ClientSize.Width);
            int h = Math.Max(200, targetControl.ClientSize.Height);

            Random rnd = new Random(42);

            for (int i = 0; i < MaxNodes; i++)
            {
                nodes.Add(new NetNode
                {
                    X = (float)(rnd.NextDouble() * w),
                    Y = (float)(rnd.NextDouble() * h),
                    VX = (float)((rnd.NextDouble() - 0.5) * 0.4),
                    VY = (float)((rnd.NextDouble() - 0.5) * 0.4)
                });
            }
        }

        private void targetControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (targetControl == null || targetControl.IsDisposed) return;
            if (targetControl.ClientSize.Width <= 0 || targetControl.ClientSize.Height <= 0) return;

            targetMouse.X = (float)e.X;
            targetMouse.Y = (float)e.Y;
        }

        private void targetControl_Resize(object sender, EventArgs e)
        {
            if (disposed || targetControl == null || targetControl.IsDisposed) return;

            EnsureBackBuffer();
            RenderFrameToBuffer();
            targetControl.Invalidate();
        }

        private void animTimer_Tick(object sender, EventArgs e)
        {
            if (disposed || isPaused || targetControl == null || targetControl.IsDisposed) return;

            // Nie obciążaj CPU gdy okno (np. Badsector_login po ukryciu) jest niewidoczne lub zminimalizowane
            if (!targetControl.Visible) return;
            Form parentForm = targetControl.FindForm();
            if (parentForm != null && (!parentForm.Visible || parentForm.WindowState == FormWindowState.Minimized)) return;

            // Skalujemy krok czasu (0.0128f przy 16ms odpowiada dokładnie dawnej prędkości 0.008f przy 10ms)
            timeStep += 0.0125f;

            float w = Math.Max(100, targetControl.ClientSize.Width);
            float h = Math.Max(100, targetControl.ClientSize.Height);

            // 1. Mouse interaction - 3D Wave
            float rawNormX = ((targetMouse.X / w) - 0.5f) * 0.25f;
            float rawNormY = ((targetMouse.Y / h) - 0.5f) * 0.25f;

            currentWaveMouse.X += (rawNormX * 10.0f - currentWaveMouse.X) * 0.03f;
            currentWaveMouse.Y += (rawNormY * 5.0f - currentWaveMouse.Y) * 0.03f;

            // 2. Mouse interaction - Plexus
            currentNetworkMouse.X += (targetMouse.X - currentNetworkMouse.X) * 0.045f;
            currentNetworkMouse.Y += (targetMouse.Y - currentNetworkMouse.Y) * 0.045f;

            // 3. Update Plexus nodes
            float speedFactor = 1.5f;
            float maxY = h * 0.75f;
            for (int i = 0; i < nodes.Count; i++)
            {
                var node = nodes[i];
                node.X += node.VX * speedFactor;
                node.Y += node.VY * speedFactor;

                if (node.X < 0 || node.X > w)
                {
                    node.VX *= -1;
                }

                if (node.Y < 0 || node.Y > maxY)
                {
                    node.VY *= -1;
                }
            }

            EnsureBackBuffer();
            RenderFrameToBuffer();
            targetControl.Invalidate();
        }

        private void RenderFrameToBuffer()
        {
            if (bufferGraphics == null || backBuffer == null) return;

            int w = backBuffer.Width;
            int h = backBuffer.Height;
            if (w <= 0 || h <= 0) return;

            Graphics g = bufferGraphics;
            g.Clear(bgClearColor);

            // AntiAlias dla linii Plexusa
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // ==========================================
            // 1. GLOBAL NETWORK / PLEXUS
            // ==========================================
            int nodeCount = nodes.Count;
            for (int i = 0; i < nodeCount; i++)
            {
                var n1 = nodes[i];

                float dx = n1.X - currentNetworkMouse.X;
                float dy = n1.Y - currentNetworkMouse.Y;
                float distSqToMouse = dx * dx + dy * dy;

                if (distSqToMouse < 22500.0f) // 150^2
                {
                    float distToMouse = (float)Math.Sqrt(distSqToMouse);
                    int mouseAlpha = (int)(50.0f * (1.0f - (distToMouse / 150.0f)));
                    if (mouseAlpha > 0 && mouseAlpha < 64)
                    {
                        g.DrawLine(
                            alphaPens[mouseAlpha],
                            n1.X,
                            n1.Y,
                            currentNetworkMouse.X,
                            currentNetworkMouse.Y
                        );
                    }
                }

                for (int j = i + 1; j < nodeCount; j++)
                {
                    var n2 = nodes[j];
                    float ndx = n1.X - n2.X;
                    float ndy = n1.Y - n2.Y;
                    float distSq = ndx * ndx + ndy * ndy;

                    if (distSq < 16900.0f) // 130^2 (unikamy Math.Sqrt dla dalekich par!)
                    {
                        float dist = (float)Math.Sqrt(distSq);
                        int alpha = (int)(40.0f * (1.0f - (dist / 130.0f)));
                        if (alpha > 0 && alpha < 64)
                        {
                            g.DrawLine(alphaPens[alpha], n1.X, n1.Y, n2.X, n2.Y);
                        }
                    }
                }

                g.FillEllipse(
                    nodeBrush,
                    n1.X - 2.0f,
                    n1.Y - 2.0f,
                    4.0f,
                    4.0f
                );
            }

            // ==========================================
            // 2. 3D WAVE GRID (Z TABLICOWANIEM SIN/COS + BEZ AA DLA MAŁYCH PUNKTÓW = 60+ FPS!)
            // ==========================================
            g.SmoothingMode = SmoothingMode.None;
            float camY = 12.0f - (currentWaveMouse.Y * 0.5f);
            float camZ = 42.0f;
            float fov = (float)Math.Max(w, h) * 1.15f;
            float halfW = w * 0.5f;
            float baseScreenY = h * 0.48f;
            float fadeThresholdY = h * 0.35f;
            float invFadeThresholdY = 1.0f / Math.Max(1.0f, fadeThresholdY);

            // Prekalkulacja Sin dla X (120 razy) oraz Cos dla Z (90 razy) zamiast 10 800 razy!
            for (int x = 0; x < Cols; x++)
            {
                sinTableX[x] = (float)Math.Sin(x * 0.16f + timeStep) * 1.2f;
            }
            for (int z = 0; z < Rows; z++)
            {
                cosTableZ[z] = (float)Math.Cos(z * 0.16f + timeStep) * 1.2f;
            }

            for (int x = 0; x < Cols; x++)
            {
                float px = (x - (Cols * 0.5f)) * 2.6f - currentWaveMouse.X;
                float sinX = sinTableX[x];

                for (int z = 0; z < Rows; z++)
                {
                    float pz = (z - (Rows * 0.5f)) * 2.0f;
                    float dz = camZ - pz;

                    if (dz > 2.0f && dz < 110.0f)
                    {
                        float py = sinX + cosTableZ[z];
                        float scale = fov / dz;

                        float screenX = halfW + (px * scale);
                        if (screenX < -15.0f || screenX > w + 15.0f) continue;

                        float screenY = baseScreenY + ((camY - py) * scale);
                        if (screenY < -15.0f || screenY > h + 15.0f) continue;

                        float depthAlpha = (105.0f - dz) * (1.0f / 70.0f);
                        if (depthAlpha <= 0.0f) continue;
                        if (depthAlpha > 1.0f) depthAlpha = 1.0f;

                        float topFade = 1.0f;
                        if (screenY < fadeThresholdY)
                        {
                            topFade = screenY * invFadeThresholdY;
                            if (topFade <= 0.0f) continue;
                            topFade *= topFade;
                        }

                        int alpha = (int)(170.0f * depthAlpha * topFade);
                        if (alpha > 0)
                        {
                            if (alpha > 255) alpha = 255;
                            float dotSize = 4.2f * (32.0f / dz);
                            if (dotSize < 1.3f) dotSize = 1.3f;

                            if (dotSize < 2.6f)
                                g.FillRectangle(alphaBrushes[alpha], screenX, screenY, dotSize, dotSize);
                            else
                                g.FillEllipse(alphaBrushes[alpha], screenX, screenY, dotSize, dotSize);
                        }
                    }
                }
            }
        }

        private void targetControl_Paint(object sender, PaintEventArgs e)
        {
            if (disposed || targetControl == null) return;

            if (backBuffer != null)
            {
                // Błyskawiczne przekopiowanie gotowego bufora (również dla przezroczystych kontrolek potomnych Guna2!)
                e.Graphics.CompositingMode = CompositingMode.SourceCopy;
                e.Graphics.DrawImageUnscaled(backBuffer, 0, 0);
                e.Graphics.CompositingMode = CompositingMode.SourceOver;
            }
            else
            {
                e.Graphics.Clear(bgClearColor);
            }
        }

        private void targetControl_Disposed(object sender, EventArgs e)
        {
            Dispose();
        }

        public void Dispose()
        {
            if (disposed) return;

            disposed = true;

            animTimer.Stop();
            animTimer.Tick -= animTimer_Tick;
            animTimer.Dispose();

            if (targetControl != null)
            {
                targetControl.MouseMove -= targetControl_MouseMove;
                targetControl.Paint -= targetControl_Paint;
                targetControl.Resize -= targetControl_Resize;
                targetControl.Disposed -= targetControl_Disposed;

                if (attached.ContainsKey(targetControl) &&
                    object.ReferenceEquals(attached[targetControl], this))
                {
                    attached.Remove(targetControl);
                }
            }

            if (bufferGraphics != null)
            {
                bufferGraphics.Dispose();
                bufferGraphics = null;
            }

            if (backBuffer != null)
            {
                backBuffer.Dispose();
                backBuffer = null;
            }

            for (int i = 0; i < alphaBrushes.Length; i++)
            {
                if (alphaBrushes[i] != null) alphaBrushes[i].Dispose();
            }

            for (int i = 0; i < alphaPens.Length; i++)
            {
                if (alphaPens[i] != null) alphaPens[i].Dispose();
            }

            if (nodeBrush != null) nodeBrush.Dispose();

            nodes.Clear();
            targetControl = null;
        }
    }
}