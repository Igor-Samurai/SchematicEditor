using SchematicEditor.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchematicEditor.Converters
{
    public class DirectorConverter
    {
        private AllConverters _allConverters;

        public DirectorConverter()
        {
            _allConverters = new AllConverters();
        }

        public List<string> BlockConverting(string CoordinateX, string CoordinateY, string TypeBlock, string StateBlock, out float ResultCoordinateX, out float ResultCoordinateY, out TypeBlock ResultTypeBlock, out StateBlock ResultStateBlock)
        {
            List<string> errors = new List<string>();
            var errorConversionX = _allConverters.ConvertStringToFloatForCoordinateX(CoordinateX, out ResultCoordinateX);
            if (errorConversionX != null)
            {
                errors.Add(errorConversionX);
            }

            var errorConversionY = _allConverters.ConvertStringToFloatForCoordinateY(CoordinateY, out ResultCoordinateY);
            if (errorConversionY != null)
            {
                errors.Add(errorConversionY);
            }

            var errorConversionTypeBlock = _allConverters.ConvertStringToTypeBlock(TypeBlock, out ResultTypeBlock);
            if (errorConversionTypeBlock != null)
            {
                errors.Add(errorConversionTypeBlock);
            }

            var errorConversionStateBlock = _allConverters.ConvertStringToStateBlock(StateBlock, out ResultStateBlock);
            if (errorConversionStateBlock != null)
            {
                errors.Add(errorConversionStateBlock);
            }

            return errors;
        }

    }
}
