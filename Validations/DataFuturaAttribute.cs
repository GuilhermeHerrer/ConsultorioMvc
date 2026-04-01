using System.ComponentModel.DataAnnotations;

namespace ConsultorioMVC.Validations
{
    public class DataFuturaAttribute : ValidationAttribute
    {
        public override bool IsValid(object valor)
        {
            if (valor is DateTime date)
                return date > DateTime.Now;
            return false;
        }
    }
}
