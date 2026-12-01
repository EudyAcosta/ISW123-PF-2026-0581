    namespace DealerMotos.Modelos;

    public class Moto : Motocicleta
    {
        public int Cilindraje { get; set; }

        public Moto(string marca, string modelo, decimal precio, int cilindraje)
        : base(marca, modelo, precio)
        {
            Cilindraje = cilindraje;
        }


        public override string Describir()
        {
            return $"Moto {Marca} {Modelo} de {Cilindraje}cc";
        }

    }