# Cómo regenerar el informe

El informe final es `Documento/Informe_Taller_Simulacion_M1.pdf`. Su versión editable es el `.docx` del mismo nombre: todas las ecuaciones son nativas del editor de ecuaciones de Word.

Para cambios pequeños (nombres, fecha, una frase), edita el `.docx` en Word y usa **Guardar como → PDF**.

Para regenerarlo desde cero, por ejemplo si cambian los parámetros o el motor:

1. Exporta los datos del motor C#. Esto ejecuta las pruebas y escribe los CSV en `Documento/datos`:
   ```
   SimuladorTresMasas.Pruebas.exe Documento\datos
   ```
2. Genera las figuras (requiere Python con `numpy` y `matplotlib`):
   ```
   python Documento/fuentes/figuras.py
   ```
3. Genera el borrador (requiere `python-docx`):
   ```
   python Documento/fuentes/construir_documento.py
   ```
4. Convierte las fórmulas en ecuaciones de Word y exporta el PDF (requiere Microsoft Word):
   ```
   powershell -ExecutionPolicy Bypass -File Documento\fuentes\ecuaciones_word.ps1 ^
       <ruta>\Documento\borrador.docx <ruta>\Documento\Informe_Taller_Simulacion_M1.docx <ruta>\Documento\Informe_Taller_Simulacion_M1.pdf
   ```
   Usa rutas absolutas dentro de la carpeta del proyecto. Si Word guarda en `%TEMP%`, el proceso se bloquea.
