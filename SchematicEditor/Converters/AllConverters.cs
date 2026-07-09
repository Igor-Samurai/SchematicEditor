using SchematicEditor.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchematicEditor.Converters
{
    public class AllConverters
    {
        public string? ConvertStringToFloatForCoordinateX(string XCoordinateValue, out float XCoordinateResult)
        {
            if (float.TryParse(XCoordinateValue, out float FloatValue))
            {
                XCoordinateResult = FloatValue;
                return null;
            }
            else
            {
                XCoordinateResult = float.NaN;
                return $"Координата X со значением '{XCoordinateValue}' не может быть конвертирована во float";
            }
        }

        public string? ConvertStringToFloatForCoordinateY(string YCoordinateValue, out float YCoordinateResult)
        {
            if (float.TryParse(YCoordinateValue, out float FloatValue))
            {
                YCoordinateResult = FloatValue;
                return null;
            }
            else
            {
                YCoordinateResult = float.NaN;
                return $"Координата Y со значением '{YCoordinateValue}' не может быть конвертирована во float";
            }
        }

        public string? ConvertStringToTypeBlock(string TypeBlockString, out TypeBlock TypeBlockResult)
        {
            if (Enum.TryParse(TypeBlockString, out TypeBlock type))
            {
                TypeBlockResult = type;
                return null;
            }
            else
            {
                TypeBlockResult = TypeBlock.None;
                return $"Строка {TypeBlockString} не может быть распознана, как тип блока";
            }
        }

        public string? ConvertStringToStateBlock(string StateBlockString, out StateBlock StateBlockResult)
        {
            if (Enum.TryParse(StateBlockString, out StateBlock type))
            {
                StateBlockResult = type;
                return null;
            }
            else
            {
                StateBlockResult = StateBlock.Active;
                return $"Строка {StateBlockString} не может быть распознана, как состояние блока";
            }
        }
    }
}
