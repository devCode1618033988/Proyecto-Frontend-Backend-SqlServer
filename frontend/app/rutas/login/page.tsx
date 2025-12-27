// Permite usar hooks estado efectos y eventos del usuario
"use client"
// Importa el hook personalizado que maneja la lógica de inicio de sesion
import LoginHook from "../../hooks/useLoginHook"

const page = () => {
  // Desestructura los valores y funciones del hook personalizado LoginHook
  const { Correo, setCorreo, Password, setPassword, Login } = LoginHook();

    // Retorna la interfaz del componente
  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
      <div className="w-full max-w-md bg-white shadow-md rounded-xl p-6">

        <h2 className="text-2xl font-semibold text-gray-800 text-center mb-6">
          Iniciar Sesión
        </h2>

        <form onSubmit={Login} className="space-y-4">
          <input
            className="w-full px-3 py-2 border border-gray-300 rounded-lg bg-gray-50 focus:outline-none focus:ring-2 focus:ring-blue-500"
            placeholder="Correo"
            value={Correo}
            onChange={e => setCorreo(e.target.value)}
          />

          <input
            className="w-full px-3 py-2 border border-gray-300 rounded-lg bg-gray-50 focus:outline-none focus:ring-2 focus:ring-blue-500"
            type="password"
            placeholder="Contraseña"
            value={Password}
            onChange={e => setPassword(e.target.value)}
          />

          <button
            className="w-full py-2 bg-blue-600 text-white font-medium rounded-lg hover:bg-blue-700 transition"
          >
            Enviar
          </button>
        </form>

        <p className="text-center text-gray-600 mt-4">
          ¿No tienes cuenta?
          <br />
          <a href="/rutas/registrar" className="text-blue-600 hover:underline">
            Registrarse
          </a>
        </p>

      </div>
    </div>
  )
}

export default page