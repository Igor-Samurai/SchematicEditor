using System;
using System.Collections.Generic;
using System.Text;

namespace SchematicEditor.Validate
{
    public class DirectorValidation
    {
        private AllValidation _allValidation;
        public DirectorValidation()
        {
            _allValidation = new AllValidation();
        }

        public List<string> BlockValidate(string Name, float CoordinateX, float CoordinateY)
        {
            List<string> _errors = new List<string>();
            var ErrorValidationName = _allValidation.FindErrorValidationNameBlockOnNullOrEmpty(Name);
            if (ErrorValidationName is not null)
            {
                _errors.Add(ErrorValidationName);
            };

            var ErrorValidationCoordinateX = _allValidation.FindErrorValidationCoordinateBlockX(CoordinateX);
            if (ErrorValidationCoordinateX is not null)
            {
                _errors.Add(ErrorValidationCoordinateX);
            };
            var ErrorValidationCoordinateY = _allValidation.FindErrorValidationCoordinateBlockX(CoordinateY);
            if (ErrorValidationCoordinateY is not null)
            {
                _errors.Add(ErrorValidationCoordinateY);
            };

            return _errors;
        }


    }
}
