    namespace DealerMotos.Modelos;

    public abstract class Motocicleta
    {


       private decimal _precio;

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public EstadoMoto Estado { get; set; }


        public decimal Precio
        {
            get { return _precio; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Precio), "El precio debe ser mayor que cero.");

                _precio = value;
            }
        }


    public Motocicleta(string marca, string modelo, decimal precio)
    {


        Marca = marca;
        Modelo = modelo;
        Precio = precio;
        Estado = EstadoMoto.Disponible;
    }
    



        public abstract string Describir();

    }