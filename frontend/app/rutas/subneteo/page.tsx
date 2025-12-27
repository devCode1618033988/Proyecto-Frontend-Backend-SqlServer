"use client";

import { useState } from "react";
import { useSubneteo } from "../../hooks/useSubneteoHook";
import useNavegacion from "../../navegacion/Navegacion";

const Page = () => {
  const { data, loading, error, crearSubneteo } = useSubneteo();

  const [ip, setIp] = useState("");
  const [cidr, setCidr] = useState("");
  const [numeroSubredes, setNumeroSubredes] = useState("");

  const Submit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    crearSubneteo({
      Ip: ip,
      CIDR: cidr,
      NumeroSubredes: numeroSubredes
    });
  };

  const { Atras } = useNavegacion();

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
      <div className="w-full max-w-md bg-white shadow-md rounded-xl p-6">

        <h1 className="text-2xl font-semibold text-gray-800 text-center mb-6">
          Subneteo
        </h1>

        <form onSubmit={Submit} className="space-y-4">

          <input
            placeholder="IP"
            value={ip}
            onChange={(e) => setIp(e.target.value)}
            className="w-full px-3 py-2 bg-gray-50 border border-gray-300 rounded-lg 
                       focus:outline-none focus:ring-2 focus:ring-blue-500"
          />

          <input
            placeholder="CIDR (ej. 24)"
            value={cidr}
            onChange={(e) => setCidr(e.target.value)}
            className="w-full px-3 py-2 bg-gray-50 border border-gray-300 rounded-lg 
                       focus:outline-none focus:ring-2 focus:ring-blue-500"
          />

          <input
            placeholder="Número de subredes"
            value={numeroSubredes}
            onChange={(e) => setNumeroSubredes(e.target.value)}
            className="w-full px-3 py-2 bg-gray-50 border border-gray-300 rounded-lg 
                       focus:outline-none focus:ring-2 focus:ring-blue-500"
          />

          <button
            type="submit"
            className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
          >
            {loading ? "Procesando..." : "Calcular"}
          </button>

          <button
            type="button"
            onClick={Atras}
            className="w-full py-2 bg-gray-700 text-white rounded-lg hover:bg-gray-800 transition"
          >
            Atrás
          </button>
        </form>

        {error && (
          <p className="text-red-600 text-center mt-4">{error}</p>
        )}

        {data && (
          <div className="mt-6 p-4 bg-green-100 text-green-700 rounded-lg">
            <h2 className="text-xl font-semibold mb-2">Resultado</h2>
            <p><strong>ID:</strong> {data.id}</p>
            <p><strong>Host:</strong> {data.host}</p>
            <p><strong>Broadcast:</strong> {data.broadcast}</p>
            <p><strong>Rango usable:</strong> {data.rangoNumericoIpUsables}</p>
          </div>
        )}

      </div>
    </div>
  );
};

export default Page;








