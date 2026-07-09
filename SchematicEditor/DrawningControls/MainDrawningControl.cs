using SchematicEditor.Domain;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SchematicEditor.DrawningControls
{
    public class MainDrawingControl : Control
    {
        private List<Block> _blocks;
        public MainDrawingControl(List<Block> Blocks)
        {
            // Важные стили:
            // - UserPaint: рисуем сами
            // - AllPaintingInWmPaint: исключаем мерцание при стирании фона
            // - OptimizedDoubleBuffer: аппаратная двойная буферизация
            // - ResizeRedraw: перерисовывать при изменении размера
            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White; // фон по умолчанию
            this.Visible = true;
            _blocks = Blocks;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;



            foreach (var block in _blocks)
            {
                block.DrawBlock(g);
            }

            //// Ваш код рисования, например:
            //using (Pen pen = new Pen(Color.Red, 3))
            //{
            //    g.DrawEllipse(pen, 5, 5, this.Width - 10, this.Height - 10);
            //}
            //g.DrawString("Собственный контрол",
            //             this.Font, Brushes.DarkBlue, 15, this.Height / 2 - 10);
        }

        // Если нужно перерисовать — вызывайте Invalidate() извне или внутри
        public void UpdateDrawing()
        {
            this.Invalidate(); // помечает весь контрол к перерисовке
        }
    }
}
