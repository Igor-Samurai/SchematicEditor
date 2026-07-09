using SchematicEditor.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace SchematicEditor.Domain
{
    public class Square : Block
    {
        public float Side { get; set; }
        public Square(string Name, float X, float Y, StateBlock State, float Side) : base(Name, TypeBlock.Square, X, Y, State)
        {
            this.Side = Side;
        }

        public override void DrawBlock(Graphics G)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                Color ColorBrush = Color.OrangeRed;

                if (State == StateBlock.Disabled)
                {
                    ColorBrush = Color.LightGray;
                }

                using (Brush brush = new SolidBrush(ColorBrush))
                {
                    G.FillRectangle(brush, X, Y, Side, Side);
                }
                using (Pen pen = new Pen(Color.DarkRed, 2))
                {
                    G.DrawRectangle(pen, X, Y, Side, Side);
                }

                using (Brush textBrush = new SolidBrush(Color.Black))
                {
                    G.DrawString(Name, new Font("Arial", 10, FontStyle.Bold), textBrush, X+Side/2, Y+Side/2, sf);
                }
            }
        }

        public override XElement ToXml()
        {
            return new XElement("Square",
                new XElement("Name", Name),
                new XElement("Type", Type),  
                new XElement("X", X),
                new XElement("Y", Y),
                new XElement("State", State)
            //new XElement("Side", Side)
            );
        }
    }
}
