//app/hooks/usePerfilHook.tsx
"use client"

import { useRouter } from "next/navigation"
import { useEffect,useState } from "react"

interface Usuario{
    id:number,
    alias:string,
    nombre:string,
    apellido:string,
    correo:string,
}

const usePerfilHook = () => {
  const router = useRouter();
  const [usuario,setUsuario] = useState<Usuario | null>(null);
  const [error,setError] = useState<string>("");
  const [loading,setLoading] = useState<boolean>(false);

  useEffect(()=>{
      const fetchUsuarioData = async ()=>{
          const token = localStorage.getItem("token");
          if(!token){
              setError("No se encontró token");
              return;
          }

          try {
              const peticion = await fetch("http://localhost:5100/luznet/edu/perfil",{
                  method:"GET",
                  headers:{
                      "Content-Type":"application/json",
                      Authorization:`Bearer ${token}`,
                  },
              });
           

              if(!peticion.ok){
                  throw new Error("No se pudo obtener el usuario");
              }

              const data:Usuario = await peticion.json();
                console.log("Datos recibidos:", data);
              setUsuario(data);
              
          } catch (error:unknown) {
              if(error instanceof Error){
                  setError(error.message)
              } else {
                  setError("Error desconocido")
              }
          }
      }

      fetchUsuarioData();
  },[])

  return { usuario, error,loading };
}

export default usePerfilHook;
