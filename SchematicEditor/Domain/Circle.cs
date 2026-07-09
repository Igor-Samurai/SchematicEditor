using SchematicEditor.Enums;
using System.Xml.Linq;

namespace SchematicEditor.Domain
{
    public class Circle: Block
    {
        public float Radius { get; set; }
        public Circle(string Name, float X, float Y, StateBlock State, float Radius) : base(Name, TypeBlock.Circle, X, Y, State)
        { 
            this.Radius = Radius;
        }

        public override void DrawBlock(Graphics G)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                float diameter = Radius * 2;

                Color ColorBrush = Color.CornflowerBlue;

                if (State == StateBlock.Disabled)
                {
                    ColorBrush = Color.LightGray;
                }
                // Закрашиваем
                using (Brush brush = new SolidBrush(ColorBrush))
                {
                    G.FillEllipse(brush, X, Y, diameter, diameter);
                }

                //Контур
                using (Pen pen = new Pen(Color.DarkBlue, 2))
                {
                    G.DrawEllipse(pen, X, Y, diameter, diameter);
                }

                // Текст
                using (Brush textBrush = new SolidBrush(Color.Black))
                {
                    G.DrawString(Name, new Font("Arial", 10, FontStyle.Bold), textBrush, X+Radius, Y+Radius, sf);
                }
            }
        }

        public override XElement ToXml()
        {
            return new XElement("Circle",
                new XElement("Name", Name),
                new XElement("Type", Type),
                new XElement("X", X),
                new XElement("Y", Y),
                new XElement("State", State)
            //new XElement("Radius", Radius)
            );
        }

    }
}
