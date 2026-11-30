# SeguridadInformatica_Criptografia

Aplicación de consola en C# que demuestra el cifrado simétrico, el cifrado asimétrico y el cálculo de hashes.

## Requisitos

- SDK de .NET 10.

## Ejecución

Desde la carpeta del proyecto, ejecuta:

```bash
dotnet run
```

El programa usa un mensaje definido en `Program.cs` y muestra en la consola el resultado de cada demostración.

| Algoritmo | Qué muestra |
| --- | --- |
| AES-256-GCM | Cifra y descifra el mensaje con la misma clave y usa una etiqueta de autenticación para verificar su integridad. |
| RSA-2048 con OAEP-SHA-256 | Cifra el mensaje con la clave pública y lo recupera con la clave privada. |
| SHA-256 | Calcula y compara los hashes del mensaje original y del modificado. Cada hash tiene 256 bits. |

Los ejemplos de AES y RSA muestran el texto cifrado en Base64. El ejemplo de SHA-256 muestra los hashes en hexadecimal.
