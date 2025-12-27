//app/hooks/useRegistroHook.tsx
'use client'
import { FormEvent,useState } from "react"
import { useRouter } from "next/navigation"
const useRegistroHook = () => {

    const [Alias,setAlias]= useState("");
    const [Nombre,setNombre]= useState("");
    const [Apellido,setApellido]= useState("");
    const [Correo,setCorreo]= useState("");
    const [Password,setPassword]= useState("");
    const [ConfirmacionPassword,setConfirmacionPassword]= useState("");
    const router = useRouter();

    const Registro = async (e:FormEvent<HTMLFormElement>)=>{
        e.preventDefault();
        if(Password !== ConfirmacionPassword){
            alert("Las contraseñas no coinciden");
            return;
        }
        const peticion = await fetch("http://localhost:5100/luznet/edu/registrar",{
         method:"POST",
         headers:{"Content-Type":"application/json"},
         body:JSON.stringify({Alias,Nombre,Apellido,Correo,Password,ConfirmacionPassword})
        })

        const data = await peticion.json()
        console.log(data)
        if(peticion.ok){
            alert("Registro Exitoso");
            router.push("/rutas/login")
        }else{
            alert("Error al Registrarse")
        }
    }

return {
    Alias,
    Nombre,
    Apellido,
    Correo,
    Password,
    ConfirmacionPassword,
    setAlias,
    setNombre,
    setApellido,
    setCorreo,
    setPassword,
    setConfirmacionPassword,
    Registro,
    
  };


}

export default useRegistroHook;
