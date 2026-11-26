# EV9: Interfaces y manejo de excepciones en C#

Este repositorio contiene los dos retos de la evidencia EV9 del programa de Análisis y Desarrollo de Software.

## Retos

- [Reto de interfaces: reproductor de música](/img/Reto-interfaces.png/)
- [Reto de excepciones: validación de edad](./img/Reto-excepciones.png/)

## Requisitos

- Tener instalado el SDK de .NET.
- Usar una terminal o Visual Studio Code.

## Cómo ejecutar los proyectos

### Reto de interfaces

Entra a la carpeta `RetoInterfaces` y ejecuta:

```bash
dotnet run
```

El programa demuestra cómo cargar una pista, reproducirla, consultar cuál está cargada, pausarla y detenerla.

### Reto de excepciones

Entra a la carpeta `RetoExcepciones` y ejecuta:

```bash
dotnet run
```

Ingresa una edad entera entre 0 y 120. Para probar los distintos casos, ejecuta el programa varias veces con entradas como:

- `25`: edad válida.
- `hola`: entrada que no es numérica.
- `130`: edad fuera del rango permitido.
- `-1`: edad negativa.

## Contenido de los retos

- **Interfaces:** declara la interfaz `IMediaPlayer` e implementa sus métodos en la clase `MusicPlayer`.
- **Excepciones:** define `EdadInvalidaException` y controla los errores de formato y las edades fuera del rango permitido.

---
**Evidencia de aprendizaje EV9 — C#**