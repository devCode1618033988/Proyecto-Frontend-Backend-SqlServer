// /hooks/useBorrarHook.ts
"use client"

import { useRouter } from "next/navigation"
import { useState } from "react"

const useBorrarHook = () => {
    const router = useRouter();
    const [error, setError] = useState<string>("");
    const [loading, setLoading] = useState<boolean>(false);
  


    const BorrarCuenta = async (usuarioId: number) => {
  
        if (!usuarioId) {
            setError("No se proporcionó un ID de usuario");
            return;
        }

        if (!confirm(" ADVERTENCIA: ¿Estás seguro de que quieres eliminar tu cuenta? Esta acción es irreversible.")) {
            return;
        }

        setLoading(true);
        setError("");

        try {
           
            const token = localStorage.getItem("token");
            
            if (!token) {
                
                router.push("/rutas/login");
                throw new Error("Sesión expirada o no iniciada. Por favor, vuelve a iniciar sesión.");
            }

         
            const peticion = await fetch(`http://localhost:5100/luznet/edu/borrar/${usuarioId}`, {
                method: "DELETE",
                headers: {
                    "Content-Type": "application/json",
                    Authorization: `Bearer ${token}`,
                }
            });

        
            if (!peticion.ok) {
                const contentType = peticion.headers.get("content-type");
                let errorMessage = `Error ${peticion.status}: No se pudo eliminar la cuenta.`;
                
                if (contentType && contentType.includes("application/json")) {
                    const errorData = await peticion.json();
                    errorMessage = errorData.message || errorMessage;
                }
                
                throw new Error(errorMessage);
            }

           
            localStorage.clear(); 
            
            alert(" Cuenta eliminada correctamente. ¡Adiós!");
            router.push("/rutas/login");

        } catch (error: unknown) {
            if (error instanceof Error) {
                setError(error.message);
            } else {
                setError(" Error desconocido al eliminar la cuenta");
            }
        } finally {
           
            setLoading(false); 
        }
    }

    return {
        error,
        loading,
        BorrarCuenta
    };
}

export default useBorrarHook;