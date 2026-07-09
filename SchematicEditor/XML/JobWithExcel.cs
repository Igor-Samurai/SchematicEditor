using SchematicEditor.Converters;
using SchematicEditor.Domain;
using SchematicEditor.Enums;
using SchematicEditor.Factories;
using SchematicEditor.Validate;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SchematicEditor.XML
{
    public class JobWithExcel
    {
        private string _pathInFile;
        private DirectorConverter _directorConverter;
        private DirectorValidation _directorValidation;
        public JobWithExcel(string PathInFile)
        {
            _pathInFile = PathInFile;
        }

        public void Deserialize(List<Block> Blocks) 
        {
            XDocument doc = XDocument.Load(_pathInFile);
            int counter = 0;
            foreach (XElement element in doc.Root.Elements())
            {
                Block block = CreateBlockFromElement(element);
                if (block != null)
                    Blocks.Add(block);
                else
                    MessageBox.Show($"Не удалось считать элемент под номером {counter}");
                counter++;
            }
        }

        public void Serialize(List<Block> Blocks)
        {
            // Строим XML-документ
            XDocument doc = new XDocument(
                new XElement("Blocks")   // корневой элемент
            );

            XElement root = doc.Root;

            foreach (var block in Blocks)
            {
                root.Add(block.ToXml());
            }

            doc.Save(_pathInFile);
        }

        private Block CreateBlockFromElement(XElement element)
        {
            string name = element.Element("Name")?.Value ?? throw new InvalidDataException("Элемент Name не найден");

            string x = element.Element("X")?.Value ?? throw new InvalidDataException("Элемент X не найден");
            string y = element.Element("Y")?.Value ?? throw new InvalidDataException("Элемент Y не найден");

            string type = element.Element("Type")?.Value ?? throw new InvalidDataException("Элемент Type не найден");
            string state = element.Element("State")?.Value ?? throw new InvalidDataException("Элемент State не найден");

            BlockFactory BF = new BlockFactory(name, x, y, type, state);
            return BF.Build();
            
            //switch (element.Name.LocalName)
            //{
            //    case "Square":
            //        float side = float.TryParse(element.Element("Side")?.Value, out var s) ? s : 0;
            //        return new Square(name, x, y, side);

            //    // Добавьте другие case для новых фигур
            //    // case "Circle": ...

            //    default:
            //        // Неизвестный тип – можно проигнорировать или выбросить исключение
            //        return null;
            //}
        }

    }
}
