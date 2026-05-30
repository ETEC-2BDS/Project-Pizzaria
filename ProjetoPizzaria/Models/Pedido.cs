namespace ProjetoPizzaria.Models
{
    // CLASSE PEDIDO E SEUS ATRIBUTOS COM O ENCAPSULAMENTO GET E SET
    // ? OU  = string.Empty; NÃO DEIXA A VARIAVEL NULA 
    public class Pedido
    {
        public string? Tamanho { get; set; } 
        public List<string>? Opcionais { get; set; }
        public string? Endereco { get; set; }
        public double ValorEntrega { get; set; }= 10.00;


        // MÉTODO CALCULAR TOTAL
        public double CalcularTotal()
        {
            double total = 0;

            //ESTRUTURA CONDICIONAL SWITCH CASE 
            total += Tamanho switch
            {
                "Pequena" => 30.00,
                "Media" => 50.00,
                "Grande" => 60.00,
                _ => 0
            };
            total += Opcionais.Count * 6.00;

            total += ValorEntrega;

            return total;
        }
    }
   
}
