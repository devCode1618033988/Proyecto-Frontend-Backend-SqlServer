//hooks/LoginHook.tsx
"use client";
import { FormEvent, useState } from "react";
import { useRouter } from "next/navigation";


const LoginHook = () => {
// Estado para almacenar el correo electrónico ingresado por el usuario
 const [Correo, setCorreo] = useState("");
 // Estado para almacenar la contraseña ingresada por el usuario
  const [Password, setPassword] = useState("");
    // router.push(): Permite redirigir a otras páginas
  const router = useRouter();

const Login = async (e: FormEvent<HTMLFormElement>) => {
  // Evita que la página se recargue al enviar el formulario
  e.preventDefault();
// Realiza una petición HTTP POST al endpoint de login del backend
    // fetch(): API nativa del navegador para hacer peticiones HTTP
  const peticion = await fetch("http://localhost:5100/luznet/edu/login", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ correo: Correo, passwordHash: Password }),
  });

  const data = await peticion.json();

  if (peticion.ok) {
    localStorage.setItem("token", data.token);
    localStorage.setItem("alias", data.alias);
localStorage.setItem("usuarioId", data.id);
  // Redirige al usuario a la página del dashboard
    router.push("/rutas/dashboard");
  } else {
    alert(data.error || "Error al iniciar sesión");
  }
};
// Retorna un objeto con los estados y funciones que serán usados por el componente
  // Esto permite al componente consumir estos valores mediante desestructuración
  return {
    Correo,
    setCorreo,
    Password,
    setPassword,
    Login,
  };

}

export default LoginHook