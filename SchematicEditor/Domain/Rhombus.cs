using SchematicEditor.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SchematicEditor.Domain
{
    public class Rhombus : Block
    {
        public float Side { get; set; }
        public float Angle { get; set; }
        public Rhombus(string Name, float X, float Y, StateBlock State, float Side, float Angle) : base(Name, TypeBlock.Rhombus, X, Y, State)
        { 
            this.Side = Side;
            this.Angle = Angle;
        }

        public override void DrawBlock(Graphics G)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                // Переводим угол в радианы
                float angleRad = Angle * (float)Math.PI / 180f;
                //float s = RhombusSide;

                //// Опорная точка (левый верхний угол описывающего прямоугольника)
                //// Разместим ромб в правой трети контрола
                //float left = this.Width * 5 / 6 - s; // примерное начало
                //float top = this.Height / 2 - s / 2;

                // Четыре вершины ромба: горизонтальная сторона снизу, вторая под углом
                PointF[] points = new PointF[4];
                points[0] = new PointF(X, Y + Side);                  // левый нижний
                points[1] = new PointF(X + Side * (float)Math.Cos(angleRad),
                                       Y + Side - Side * (float)Math.Sin(angleRad)); // правый верх
                points[2] = new PointF(X + Side + Side * (float)Math.Cos(angleRad),
                                       Y + Side - Side * (float)Math.Sin(angleRad)); // правый верх + s по горизонтали
                points[3] = new PointF(X + Side, Y + Side);              // правый нижний

                Color ColorBrush = Color.SeaGreen;

                if (State == StateBlock.Disabled)
                {
                    ColorBrush = Color.LightGray;
                }

                // Заливаем многоугольник
                using (Brush brush = new SolidBrush(ColorBrush))
                {
                    G.FillPolygon(brush, points);
                }
                using (Pen pen = new Pen(Color.DarkGreen, 2))
                {
                    G.DrawPolygon(pen, points);
                }

                // Центр для текста – среднее арифметическое вершин
                float centerX = 0, centerY = 0;
                foreach (var p in points) { centerX += p.X; centerY += p.Y; }
                centerX /= 4;
                centerY /= 4;

                // Рисуем текст, используя прямоугольник вокруг центра (или просто точку со StringFormat)
                // Проще передать RectangleF, охватывающий все точки, но можно и так:
                RectangleF textRect = new RectangleF(centerX - 50, centerY - 10, 100, 20);
                using (Brush textBrush = new SolidBrush(Color.Black))
                {
                    G.DrawString(Name, new Font("Arial", 10, FontStyle.Bold), textBrush, textRect, sf);
                }
            }
        }

        public override XElement ToXml()
        {
            return new XElement("Rhombus",
                new XElement("Name", Name),
                new XElement("Type", Type),
                new XElement("X", X),
                new XElement("Y", Y),
                new XElement("State", State)
            //new XElement("Side", Side),
            //new XElement("Angle", Angle)
            );
        }
    }
}
