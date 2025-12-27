//app/hooks/useActualizarHook.tsx
"use client";
import { FormEvent, useState, useEffect } from "react";
import { useRouter } from "next/navigation";

interface UsuarioData {
    id: number | string;
    alias: string;
    nombre: string;
    apellido: string;
    correo: string;
}

const useActualizaHook = () => {
  
    const [id, setId] = useState<string | number>(""); 
    const [Alias, setAlias] = useState("");
    const [Nombre, setNombre] = useState("");
    const [Apellido, setApellido] = useState("");
    const [Correo, setCorreo] = useState("");
    const [NuevoPassword, setNuevoPassword] = useState(""); 
    const [loading, setLoading] = useState(false);
    const [message, setMessage] = useState<string | null>(null);

    const router = useRouter();

  

    // --------------------------------------------------------
    // Cargar datos del usuario al entrar al dashboard
    // --------------------------------------------------------
    useEffect(() => {
        const cargarDatosUsuario = async () => {
            setMessage(null);
            try {
                const token = localStorage.getItem("token");
                if (!token) {
                    setMessage("Sesión expirada. Redirigiendo a Login.");
                    router.push("/rutas/login");
                    return;
                }

            
                const peticion = await fetch("http://localhost:5100/luznet/edu/perfil", {
                    method: "GET",
                    headers: {
                        "Content-Type": "application/json",
                        Authorization: `Bearer ${token}`,
                    },
                });

                if (peticion.ok) {
                    const DataUsuario: UsuarioData = await peticion.json();
                    setId(DataUsuario.id || "");
                    setAlias(DataUsuario.alias || "");
                    setNombre(DataUsuario.nombre || "");
                    setApellido(DataUsuario.apellido || "");
                    setCorreo(DataUsuario.correo || "");
                } else if (peticion.status === 401) {
                    localStorage.removeItem("token");
                    localStorage.removeItem("refresh");
                    setMessage("Token expirado o inválido. Inicia sesión de nuevo.");
                    router.push("/rutas/login");
                } else {
                    setMessage("Error al obtener datos del usuario.");
                    
                }
            } catch (error) {
                console.error("Error al cargar los datos", error);
                setMessage("Error de red al cargar los datos.");
               
            } 
        };

        cargarDatosUsuario();
   
    }, []);

    // --------------------------------------------------------
    // Actualizar Usuario
    // --------------------------------------------------------
    const Actualizar = async (e: FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        setMessage(null); 
        setLoading(true);

        try {
            // 1. Verificar ID y Token
            if (!id) {
                setMessage("Error: ID de usuario no cargado. Recarga la página.");
                setLoading(false);
               
                return;
            }

            const token = localStorage.getItem("token");
            if (!token) {
                setMessage("No estás autenticado. Redirigiendo.");
                router.push("/rutas/login");
                return;
            }

            // 2. Construir el payload
            // Solo incluimos la contraseña si tiene valor (después de trim)
            const payload: any = {
                alias: Alias,
                nombre: Nombre,
                apellido: Apellido,
                correo: Correo,
            };

            const passwordTrimmed = NuevoPassword.trim();
            if (passwordTrimmed !== "") {
                payload.nuevoPassword = passwordTrimmed;
            }
                  console.log("ID del usuario que se enviará:", id);
            // 3. Realizar la petición
           
            const peticion = await fetch(`http://localhost:5100/luznet/edu/actualizar/${id}`, {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json",
                    Authorization: `Bearer ${token}`,
                },
                body: JSON.stringify(payload),
            });

            // 4. Manejar la respuesta
            let data = null;
            try {
               
                const contentType = peticion.headers.get("content-type");
                if (contentType && contentType.includes("application/json")) {
                    data = await peticion.json();
                }
            } catch (jsonError) {
                console.warn("Respuesta de API no JSON o vacía.", jsonError);
            }

            if (peticion.ok) {
    if (data?.token) {
        localStorage.setItem("token", data.token); 
    }

    setMessage("Actualización Exitosa");
    setNuevoPassword("");

    router.push("/rutas/dashboard");
    return;
}
            
        } catch (error) {
            console.error("Error inesperado:", error);
            setMessage("Ocurrió un error inesperado de red.");
        } finally {
            setLoading(false);
        }
    };

    return {
        Alias, setAlias,
        Nombre, setNombre,
        Apellido, setApellido,
        Correo, setCorreo,
        NuevoPassword, setNuevoPassword,
        loading,
        message, 
        Actualizar,
    };
};

export default useActualizaHook;
