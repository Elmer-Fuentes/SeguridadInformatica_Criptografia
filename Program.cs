using System.Security.Cryptography;
using System.Text;

// Autor: Elmer Fuentes
// Algoritmo de cifrado simétrico AES-256

string mensaje = "Universidad Galileo - Seguridad Informatica";
byte[] datos = Encoding.UTF8.GetBytes(mensaje);

byte[] clave = RandomNumberGenerator.GetBytes(32);
byte[] nonce = RandomNumberGenerator.GetBytes(12);
byte[] etiqueta = new byte[16];
byte[] cifrado = new byte[datos.Length];
byte[] descifrado = new byte[datos.Length];

using var aes = new AesGcm(clave, 16);

// Cifrar mensaje
aes.Encrypt(nonce, datos, cifrado, etiqueta);

// Descifrar mensaje
aes.Decrypt(nonce, cifrado, etiqueta, descifrado);

Console.WriteLine("=== CIFRADO SIMETRICO AES-256 ===");
Console.WriteLine();
Console.WriteLine($"Mensaje original: {mensaje}");
Console.WriteLine($"Longitud de clave: {clave.Length * 8} bits");
Console.WriteLine($"Mensaje cifrado: {Convert.ToBase64String(cifrado)}");
Console.WriteLine($"Mensaje descifrado: {Encoding.UTF8.GetString(descifrado)}");
Console.WriteLine();
Console.WriteLine("Proceso finalizado correctamente.");




// Autor: Elmer Fuentes
// Algoritmo de cifrado asimetrico RSA-2048

using var rsa = RSA.Create(2048);

// Generar y exportar clave publica
byte[] clavePublica = rsa.ExportRSAPublicKey();

using var rsaPublico = RSA.Create();
rsaPublico.ImportRSAPublicKey(clavePublica, out _);

// Cifrar con la clave publica
byte[] cifradoRSA = rsaPublico.Encrypt(
    datos, RSAEncryptionPadding.OaepSHA256);

// Descifrar con la clave privada
byte[] descifradoRSA = rsa.Decrypt(
    cifradoRSA, RSAEncryptionPadding.OaepSHA256);

Console.WriteLine();
Console.WriteLine("=== CIFRADO ASIMETRICO RSA-2048 ===");
Console.WriteLine($"Mensaje original: {mensaje}");
Console.WriteLine($"Longitud de clave: {rsa.KeySize} bits");
Console.WriteLine($"Mensaje cifrado: {Convert.ToBase64String(cifradoRSA)}");
Console.WriteLine($"Mensaje descifrado: {Encoding.UTF8.GetString(descifradoRSA)}");
Console.WriteLine("Proceso finalizado correctamente.");


// Autor: Elmer Fuentes
// Algoritmo de funcion hash SHA-256

string mensajeModificado = mensaje + ".";

// Generar hash del mensaje original
byte[] hashOriginal = SHA256.HashData(
    Encoding.UTF8.GetBytes(mensaje));

// Generar hash del mensaje modificado
byte[] hashModificado = SHA256.HashData(
    Encoding.UTF8.GetBytes(mensajeModificado));

// Comparar ambos hashes
bool iguales = hashOriginal.SequenceEqual(hashModificado);

Console.WriteLine();
Console.WriteLine("=== FUNCION HASH SHA-256 ===");
Console.WriteLine($"Mensaje original: {mensaje}");
Console.WriteLine($"Hash original: {Convert.ToHexString(hashOriginal)}");
Console.WriteLine();
Console.WriteLine($"Mensaje modificado: {mensajeModificado}");
Console.WriteLine($"Hash modificado: {Convert.ToHexString(hashModificado)}");
Console.WriteLine();
Console.WriteLine($"Longitud del hash: {hashOriginal.Length * 8} bits");
Console.WriteLine($"Hashes iguales: {(iguales ? "SI" : "NO")}");
Console.WriteLine("Proceso finalizado correctamente.");