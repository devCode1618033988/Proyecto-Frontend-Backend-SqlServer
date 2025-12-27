//app/hooks/useConversionHook.tsx
import { useState } from "react";

interface ConversionResponse {
  id: number;
  cantidad: number;
  unidadOriginal: string;
  unidadAConvertir: string;
  resultado: number;
}

export const useConversionHook = () => {
  const [result, setResult] = useState<ConversionResponse | null>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const convertir = async (
    cantidad: number,
    unidadOriginal: string,
    unidadAConvertir: string,
    token: string | null
  ): Promise<void> => {
    try {
      setLoading(true);
      setError(null);

      if (!token) {
        throw new Error("Token no proporcionado.");
      }

      const response = await fetch("http://localhost:5100/luznet/edu/convertir", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify({
          cantidad,
          unidadOriginal,
          unidadAConvertir,
        }),
      });

      if (!response.ok) {
        let errorMessage = `Error ${response.status}: El servidor no devolvió una respuesta JSON válida o el formato es inesperado.`;

        try {
          // Intenta leer el cuerpo como JSON
          const errData = await response.json();

          // 1. Maneja errores de BadRequest/ValidationProblem (400) de ASP.NET Core
          if (response.status === 400 && errData.errors) {
            // Concatena todos los mensajes de error de la validación del modelo
            const validationErrors = Object.values(errData.errors).flat().join(" ");
            errorMessage = `Error de validación: ${validationErrors}`;
          }
          // 2. Maneja errores de Forbid (403) o BadRequest (400) de conversión
          else if (errData.message) {
            errorMessage = errData.message;
          }

        } catch (e) {
          // Si response.json() falla, mantenemos el mensaje de error genérico inicial
          // (Esto captura el JSON.parse: unexpected character error)
          console.error("Error al parsear el cuerpo del error:", e);
        }

        throw new Error(errorMessage);
      }

      
      const data: ConversionResponse = await response.json();
      setResult(data);

    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Error desconocido en la solicitud de conversión.");
      }

    } finally {
      setLoading(false);
    }
  };

  return {
    result,
    loading,
    error,
    convertir,
  };
};
