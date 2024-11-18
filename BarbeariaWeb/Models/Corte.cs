namespace BarbeariaWeb.Models
{
    public class Corte
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Preco { get; set; }
        public string Foto { get; set; }
        public int BarbeariaId { get; set;}
        public int UtilizadorId { get; set; }

    }
}
