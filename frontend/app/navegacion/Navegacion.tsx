"use client"
import { useRouter } from 'next/navigation'
const useNavegacion = () => {
  
   const router=useRouter()

    const Perfil=()=>{
        router.push("/rutas/perfil")
    }
     const Actualizar=()=>{
        router.push("/rutas/actualizar")
    }
        const Convertir=()=>{
        router.push("/rutas/convertir")
    }
    
     const Subneteo=()=>{
        router.push("/rutas/subneteo")
    }
     const Buscar=()=>{
        router.push("/rutas/buscar")
    }
    const Borrar=()=>{
        router.push("/rutas/borrar")
    }
    const Atras=()=>{
    router.push("/rutas/dashboard")
    }
     const AtrasRegistro=()=>{
    router.push("/rutas/login")
    }

    const LogOut=()=>{
        localStorage.removeItem("token");
        localStorage.removeItem("access");
        router.push("/rutas/login")
    }

return {Perfil,Actualizar,Convertir,Subneteo,Buscar,Borrar,Atras,AtrasRegistro,LogOut}


}
export default useNavegacion