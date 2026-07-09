using SchematicEditor.Converters;
using SchematicEditor.Domain;
using SchematicEditor.Enums;
using SchematicEditor.Validate;
using System.Xml.Linq;
namespace SchematicEditor.Factories
{
    public class BlockFactory
    {
        private string _name;
        private string _x;
        private string _y;
        private string _typeBlock;
        private string _stateBlock;
        public BlockFactory(string Name, string X, string Y, string TypeBlock, string StateBlock) 
        {
            _name = Name;
            _x = X;
            _y = Y;
            _typeBlock = TypeBlock;
            _stateBlock = StateBlock;
        }



        public Block Build()
        {
            DirectorConverter DC = new DirectorConverter();
            var errorsConverting = DC.BlockConverting(_x, _y, _typeBlock, _stateBlock, out float ResultCoordinateX, out float ResultCoordinateY, out TypeBlock ResultTypeBlock, out StateBlock ResultStateBlock);
            if (errorsConverting.Count != 0)
            {
                foreach (var error in errorsConverting)
                {
                    MessageBox.Show(error);
                }
                return null;
            }



            DirectorValidation DV = new DirectorValidation();

            var errorsValidate = DV.BlockValidate(_name, ResultCoordinateX, ResultCoordinateY);
            if (errorsValidate.Count != 0)
            {
                foreach (var error in errorsValidate)
                {
                    MessageBox.Show(error);
                }
                return null;
            }

            if (ResultTypeBlock == TypeBlock.Circle)
            {
                return new Circle(_name, ResultCoordinateX, ResultCoordinateY, ResultStateBlock, 30);
            }
            else if (ResultTypeBlock == TypeBlock.Rhombus)
            {
                return new Rhombus(_name, ResultCoordinateX, ResultCoordinateY, ResultStateBlock, 60, 30);
            }
            else if (ResultTypeBlock == TypeBlock.Square)
            {
                return new Square(_name, ResultCoordinateX, ResultCoordinateY, ResultStateBlock, 50);
            }
            else
                return null; // Либо выкинуть ошибку, либо возвращать ошибку по другому
        }
    }
}
