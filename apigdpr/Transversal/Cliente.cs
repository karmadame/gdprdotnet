using apigdpr.Transversal;

namespace apigdpr.Domain;

public record Cliente(
    [PiiData] string Nombre, 
    [SensitiveData] string Correo, 
    string FechaNacimiento);
    
// public record Cliente(
//     string Nombre, 
//     string Correo, 
//     string FechaNacimiento);