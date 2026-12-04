namespace SistemaBancarioAPI.Models
{
    public class Conta
    {
        public int Id { get; set; }

        public string Titular { get; set; }

        public string TipoConta { get; set; } // Corrente, Poupança

        public decimal Saldo { get; set; }
    }
}
