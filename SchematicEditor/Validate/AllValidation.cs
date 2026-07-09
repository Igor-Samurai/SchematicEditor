using SchematicEditor.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SchematicEditor.Validate
{
    public class AllValidation
    {
        /// <summary>
        /// Проверяет имя блока на пустое и NULL значение. Имя блоке не должно быть пустым или null
        /// </summary>
        /// <param name="name"></param>
        /// <returns>null - успех, "Текст ошибки" - провал</returns>
        public string? FindErrorValidationNameBlockOnNullOrEmpty(string name)
        {
            if ((name == "") || (name == null))
            {
                return "Имя блока не должно быть пустым!";
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// Проверяет существование имени блока в списке. Имени блока в списке быть не должно.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="blocks"></param>
        /// <returns>null - успех, "Текст ошибки" - провал</returns>
        public string? FindErrorValidationNameBlockOnPresenceInlist(string name, List<Block> blocks)
        {
            if (blocks.Any(x => x.Name == name))
            {
                return "Имя блока должно быть уникальным среди других!";
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Проверяет координату X блока на отрицательное значение. Координата X не должна иметь отрицательного значения.
        /// </summary>
        /// <param name="coordinateX"></param>
        /// <returns>null - успех, "Текст ошибки" - провал</returns>
        public string? FindErrorValidationCoordinateBlockX(float coordinateX)
        {
            if (coordinateX < 0)
            {
                return "Координата X блока не может быть отрицательной!";
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Проверяет координату Y блока на отрицательное значение. Координата Y не должна иметь отрицательного значения.
        /// </summary>
        /// <param name="coordinateY"></param>
        /// <returns>null - успех, "Текст ошибки" - провал</returns>
        public string? FindErrorValidationCoordinateBlockY(float coordinateY)
        {
            if (coordinateY < 0)
            {
                return "Координата Y блока не может быть отрицательной!";
            }
            else
            {
                return null;
            }
        }

      

    }
}
