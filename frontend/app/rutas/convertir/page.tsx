//app/rutas/convertir/page.tsx
"use client";

import { useState } from "react";
import { useConversionHook } from "../../hooks/useConversionHook";
import useNavegacion from "../../navegacion/Navegacion";

const Page = () => {
  const { result, loading, error, convertir } = useConversionHook();
  const [cantidad, setCantidad] = useState<number>(0);
  const [unidadOriginal, setUnidadOriginal] = useState("");
  const [unidadAConvertir, setUnidadAConvertir] = useState("");

  const token = typeof window !== "undefined"
    ? localStorage.getItem("token")
    : null;

  const Submit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    convertir(cantidad, unidadOriginal, unidadAConvertir, token);
  };

  const { Atras } = useNavegacion();

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
      <div className="w-full max-w-md bg-white shadow-md rounded-xl p-6">

        <h1 className="text-2xl font-semibold text-gray-800 text-center mb-6">
          Conversor de Unidades de Almacenamiento
        </h1>

        <form onSubmit={Submit} className="space-y-4">

          <div className="flex flex-col">
            <label className="text-gray-700 mb-1">Cantidad</label>
            <input
              type="text"
              value={cantidad}
              onChange={(e) => setCantidad(Number(e.target.value))}
              className="w-full bg-gray-50 border border-gray-300 rounded-lg px-3 py-2 
                         focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>

          <div className="flex flex-col">
            <label className="text-gray-700 mb-1">Unidad Original</label>
            <input
              type="text"
              value={unidadOriginal}
              onChange={(e) => setUnidadOriginal(e.target.value)}
              className="w-full bg-gray-50 border border-gray-300 rounded-lg px-3 py-2 
                         focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>

          <div className="flex flex-col">
            <label className="text-gray-700 mb-1">Unidad a Convertir</label>
            <input
              type="text"
              value={unidadAConvertir}
              onChange={(e) => setUnidadAConvertir(e.target.value)}
              className="w-full bg-gray-50 border border-gray-300 rounded-lg px-3 py-2 
                         focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>

          <button
            type="submit"
            className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
          >
            Convertir
          </button>
        </form>

        {loading && (
          <p className="text-center mt-4 text-gray-600">Convirtiendo...</p>
        )}

        {error && (
          <p className="text-center mt-4 text-red-600">{error}</p>
        )}

        {result && (
          <div className="mt-6 p-4 bg-green-100 rounded-lg text-green-700">
            <h2 className="text-xl font-semibold mb-2">Resultado</h2>
            <p className="font-medium">{result.resultado}</p>
            <p className="text-sm mt-1">
              {result.cantidad} {result.unidadOriginal} → {result.unidadAConvertir}
            </p>
          </div>
        )}

        <button
          type="button"
          onClick={Atras}
          className="w-full mt-4 py-2 bg-gray-700 text-white rounded-lg hover:bg-gray-800 transition"
        >
          Atrás
        </button>

      </div>
    </div>
  );
};

export default Page;




