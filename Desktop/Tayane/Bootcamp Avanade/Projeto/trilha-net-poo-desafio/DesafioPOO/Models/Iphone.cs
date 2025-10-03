namespace DesafioPOO.Models
{

    public class Iphone : Smartphone
    {
        public Iphone(string numero, string modelo, string imei, int memoria)
        : base(numero, modelo, imei, memoria) { }

        public override void InstalarAplicativo(string nome)
        {
            if (!RegistrarAppInstalado(nome))
            {
                Console.WriteLine($"'{nome} ' já está instalado no Iphone");
            }

            Console.WriteLine($"Instalando '{nome} pela App Store ...");
         
        }
    }
}