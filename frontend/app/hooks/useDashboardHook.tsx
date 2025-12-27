// hooks/useDashboardHook.ts
import { useRouter } from "next/navigation"
import { useEffect, useState } from "react"

interface DashboardResponse {
  message: string;
}

const useDashboardHook = () => {
  //Estados para manejar las diferentes variables error,mensaje,loading
  const router = useRouter();
  const [error, setError] = useState<string>("");
  const [mensaje, setMensaje] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);

  // Hook useEffect de React que ejecuta efectos secundarios en componentes funcionales
  useEffect(() => {
    const fetchUsuarioMensaje = async () => {
      const token = localStorage.getItem("token");
      if (!token) {
        setError("No se encontró token");
        return;
      }

      try {// Realiza peticion HTTP GET al endpoint protegido del backend
        setLoading(true);
        const peticion = await fetch("http://localhost:5100/luznet/edu/dashboard", {
          method: "GET",
          headers: {
            "Content-Type": "application/json",
             // Header de autorizacion con esquema Bearer (estandar para JWT)
            Authorization: `Bearer ${token}`,
          },
        });

        if (!peticion.ok) {
          throw new Error("No se pudo obtener el usuario");
        }
        // Convierte la respuesta del servidor de JSON a objeto TypeScript
      // DashboardResponse es presumiblemente una interfaz/type definida
        const data: DashboardResponse = await peticion.json();
        console.log("Datos recibidos:", data);
        
         // Accede a la propiedad 'message' del objeto de respuesta
      // y actualiza el estado 'mensaje' con su valor
        setMensaje(data.message);

      } catch (error: unknown) {
        if (error instanceof Error) {
          setError(error.message)
        } else {
          setError("Error desconocido")
        }
      } finally {
        setLoading(false);
      }
    }
 // Ejecuta la funcion asincrona definida
    fetchUsuarioMensaje();
  }, [])
//Retorna de forma destructurada las variables
  return { mensaje, error, loading };
}

export default useDashboardHook;