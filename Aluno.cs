using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WEBAPIBCC25
{
    [Table("Aluno")]
    public class Aluno
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(35)]
        public string nome { get; set; }

        [Required]
        [StringLength(20)]
        public string disciplina { get; set; }

        public float nota { get; set; } 

    }
}
