//app/rutas/actualizar/page.tsx
"use client"

import { useRouter } from "next/navigation"
import useNavegacion from "../../navegacion/Navegacion";
import useActualizaHook from "../../hooks/useActualizarHook"

const page = () => {
    const { Atras } = useNavegacion();
    const {
        Alias, setAlias,
        Nombre, setNombre,
        Apellido, setApellido,
        Correo, setCorreo,
        NuevoPassword, setNuevoPassword,
        loading,
        message,
        Actualizar,
    } = useActualizaHook();
    
    const router = useRouter();

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
            <div className="w-full max-w-md bg-white shadow-md rounded-xl p-6">

                <h1 className="text-2xl font-semibold text-gray-800 text-center mb-6">
                    Actualización de datos
                </h1>

                {message && (
                    <div className="mb-4 p-2 bg-green-100 text-green-700 rounded-lg text-center">
                        {message}
                    </div>
                )}

                <form onSubmit={Actualizar} className="space-y-4">

                    <input
                        type="text"
                        placeholder="Alias"
                        value={Alias}
                        onChange={e => setAlias(e.target.value)}
                        className="w-full px-3 py-2 border border-gray-300 rounded-lg bg-gray-50
                                   focus:outline-none focus:ring-2 focus:ring-blue-500"
                    />

                    <input
                        type="text"
                        placeholder="Nombre"
                        value={Nombre}
                        onChange={e => setNombre(e.target.value)}
                        className="w-full px-3 py-2 border border-gray-300 rounded-lg bg-gray-50
                                   focus:outline-none focus:ring-2 focus:ring-blue-500"
                    />

                    <input
                        type="text"
                        placeholder="Apellido"
                        value={Apellido}
                        onChange={e => setApellido(e.target.value)}
                        className="w-full px-3 py-2 border border-gray-300 rounded-lg bg-gray-50
                                   focus:outline-none focus:ring-2 focus:ring-blue-500"
                    />

                    <input
                        type="email"
                        placeholder="Correo"
                        value={Correo}
                        onChange={e => setCorreo(e.target.value)}
                        className="w-full px-3 py-2 border border-gray-300 rounded-lg bg-gray-50
                                   focus:outline-none focus:ring-2 focus:ring-blue-500"
                    />

                    <input
                        type="password"
                        placeholder="Nueva Contraseña (Dejar vacío para no cambiar)"
                        value={NuevoPassword}
                        onChange={e => setNuevoPassword(e.target.value)}
                        className="w-full px-3 py-2 border border-gray-300 rounded-lg bg-gray-50
                                   focus:outline-none focus:ring-2 focus:ring-blue-500"
                    />

                    <button
                        type="submit"
                        disabled={loading}
                        className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-900 transition disabled:opacity-60"
                    >
                        {loading ? "Actualizando..." : "Enviar Actualización"}
                    </button>
                </form>

                <button
                    type="button"
                    onClick={Atras}
                    className="w-full mt-4 py-2 bg-gray-700 text-white rounded-lg hover:bg-gray-800 transition"
                >
                    Atrás
                </button>

            </div>
        </div>
    )
}

export default page;


















