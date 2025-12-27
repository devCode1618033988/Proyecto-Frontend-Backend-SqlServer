"use client"

import usePerfilHook from "../../hooks/usePerfilHook";
import useNavegacion from "../../navegacion/Navegacion";

const Page = () => {
    const { Atras, LogOut } = useNavegacion();
    const { usuario, error, loading } = usePerfilHook();

    if (loading) {
        return (
            <div className="min-h-screen flex items-center justify-center text-gray-600">
                Cargando...
            </div>
        );
    }

    if (error) {
        return (
            <div className="min-h-screen flex items-center justify-center text-red-600">
                Error: {error}
            </div>
        );
    }

    if (!usuario) {
        return (
            <div className="min-h-screen flex items-center justify-center text-gray-700">
                No se encontró información del usuario
            </div>
        );
    }

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
            <div className="w-full max-w-md bg-white shadow-md rounded-xl p-6">

                <h1 className="text-2xl font-semibold text-gray-800 text-center mb-4">
                    Perfil de usuario
                </h1>

                <div className="space-y-2 text-gray-700 mb-6">
                    <p><span className="font-medium">Nombre:</span> {usuario.nombre} {usuario.apellido}</p>
                    <p><span className="font-medium">Alias:</span> {usuario.alias}</p>
                    <p><span className="font-medium">Correo:</span> {usuario.correo}</p>
                </div>

                <div className="flex flex-col space-y-3">
                    <button
                        type="button"
                        onClick={Atras}
                        className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
                    >
                        Atrás
                    </button>

                    <button
                        type="button"
                        onClick={LogOut}
                        disabled={loading}
                        className="w-full py-2 bg-gray-700 text-white rounded-lg hover:bg-gray-800 transition"
                    >
                        Cerrar Sesión
                    </button>
                </div>

            </div>
        </div>
    );
};

export default Page;



