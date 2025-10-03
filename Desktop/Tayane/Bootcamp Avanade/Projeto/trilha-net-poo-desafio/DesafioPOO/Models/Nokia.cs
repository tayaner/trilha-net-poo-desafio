namespace DesafioPOO.Models
{
    public class Nokia : Smartphone
    {
        public Nokia(string numero, string modelo, string imei, int memoria)
        : base(numero, modelo, imei, memoria) { }

        public override void InstalarAplicativo(string nome)
        {
            if (!RegistrarAppInstalado(nome))
            {
                Console.WriteLine($"'{nome} ' já está instalado no Nokia");
                return;
            }

            Console.WriteLine($"Instalando '{nome} pela Nokia Store ...");

        }
    }
}