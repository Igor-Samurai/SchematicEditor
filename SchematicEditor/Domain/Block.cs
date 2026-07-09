using SchematicEditor.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SchematicEditor.Domain
{
    public abstract class Block
    {
        public Guid ID { get; private set; }
        public string Name { get; set; }
        public TypeBlock Type { get; } 
        public float X { get; set; }
        public float Y { get; set; }
        public StateBlock State { get; set; }

        public Block(string Name, TypeBlock Type, float X, float Y, StateBlock State)
        {
            ID = Guid.NewGuid();
            this.Name = Name;
            this.Type = Type;
            this.X = X; 
            this.Y = Y;
            this.State = State;
        }

        public abstract void DrawBlock(Graphics G);

        public abstract XElement ToXml();
    }

}
