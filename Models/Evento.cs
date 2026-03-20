using System.ComponentModel.DataAnnotations;

namespace Gestao.Models
{
    public class Evento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do evento é obrigatório")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        [Display(Name = "Data do Evento")]
        public DateTime Data { get; set; }

        //Relacionamento com Categoria
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        //Relacionamento com Local do Evento
        public int LocalId { get; set; }
        public Local? Local { get; set; }
    }
}
