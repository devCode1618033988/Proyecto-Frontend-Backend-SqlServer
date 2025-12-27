//app/rutas/borrar/page.tsx
"use client";

import { useEffect, useState } from "react";
import useNavegacion from "../../navegacion/Navegacion";
import useBorrarHook from "../../hooks/useBorrarHook";

const Page = () => {
  const { loading, error, BorrarCuenta } = useBorrarHook();
  const [usuarioId, setUsuarioId] = useState<number | null>(null);

  const { Atras, LogOut } = useNavegacion();

  useEffect(() => {
    const id = Number(localStorage.getItem("usuarioId"));
    if (id) setUsuarioId(id);
  }, []);

  const Borrar = () => {
    if (!usuarioId) {
      alert("No se encontró el ID del usuario");
      return;
    }
    BorrarCuenta(usuarioId);
  };

  return (
    <div className="max-w-lg mx-auto p-6">
      <h1 className="text-3xl font-bold text-center mb-6">
        Borrar cuenta de la BD
      </h1>

      <div className="bg-white shadow-lg rounded-2xl p-6 space-y-4 text-center">

        {error && (
          <p className="text-red-500 font-semibold">
            Error: {error}
          </p>
        )}

        <button
          onClick={Borrar}
          disabled={loading}
          className="w-full bg-red-600 text-white py-2 rounded-lg hover:bg-red-700 disabled:bg-red-300 transition"
        >
          {loading ? "Eliminando cuenta..." : "Borrar cuenta"}
        </button>

        <button
          type="button"
          onClick={Atras}
          className="w-full bg-gray-500 text-white py-2 rounded-lg hover:bg-gray-600 transition"
        >
          Atras
        </button>

        <button
          type="button"
          onClick={LogOut}
          disabled={loading}
          className="w-full bg-black text-white py-2 rounded-lg hover:bg-gray-900 disabled:bg-gray-600 transition"
        >
          Cerrar Sesión
        </button>
      </div>
    </div>
  );
};

export default Page;
