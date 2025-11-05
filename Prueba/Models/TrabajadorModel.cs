namespace Prueba.Models
{
    public class TrabajadorModel
    {
        public int IdTrabajadores { get; set; }
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public char Sexo { get; set; }
        public DateOnly? Nacimiento { get; set; }
        public byte[]? Foto { get; set; }
        public string? Direccion { get; set; }
    }
}
/*
    IdTrabajadores int identity(1,1) primary key,
	Nombres varchar(100) not null,
	Apellidos varchar(100) not null,
	TipoDocumento varchar(25) not null,
	NumeroDocumento varchar(15) not null unique,
	Sexo char(1) NOT NULL CHECK (Sexo IN ('M', 'F')),
	Nacimiento date not null,
	Foto varbinary(max) null,
	Direccion varchar(150) null
 */