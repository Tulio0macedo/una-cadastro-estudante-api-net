using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CadastroEstudanteApi.models
{
    public class Estudante
    {
        [Key]
        public int Id {get;set;}
        [Required(ErrorMessage ="coloque nome pois é obrigatorio!")]
        public String Nome {get;set;}

    }
}