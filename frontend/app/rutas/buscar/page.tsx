"use client";
import React, { useState } from 'react';
import { useBuscarHook } from '../../hooks/useBuscarHook';
import useNavegacion from "../../navegacion/Navegacion";

export const Page = () => {
  const { Atras } = useNavegacion();
  const [tipoInput, setTipoInput] = useState<'conversiones' | 'subneteos' | ''>('');

  const { 
    datos, 
    cargando, 
    error, 
    tipoSeleccionado, 
    buscarHistorial, 
    limpiarResultados 
  } = useBuscarHook();

  const Busqueda = (e: React.FormEvent) => {
    e.preventDefault();
    if (tipoInput) {
      buscarHistorial(tipoInput);
    }
  };

  const renderConversion = (item: any) => (
    <div className="p-4 bg-gray-50 rounded-lg shadow">
      <p><strong>ID:</strong> {item.id}</p>
      <p><strong>Cantidad:</strong> {item.cantidad}</p>
      <p><strong>De:</strong> {item.unidadOriginal} a {item.unidadAConvertir}</p>
      <p><strong>Resultado:</strong> {item.resultado}</p>
    </div>
  );

  const renderSubneteo = (item: any) => (
    <div className="p-4 bg-gray-50 rounded-lg shadow">
      <p><strong>ID:</strong> {item.id}</p>
      <p><strong>IP:</strong> {item.ip}/{item.cidr}</p>
      <p><strong>Hosts:</strong> {item.host}</p>
      <p><strong>Broadcast:</strong> {item.broadcast}</p>
      <p><strong>Rango IP usables:</strong> {item.rangoNumericoIpUsables}</p>
    </div>
  );

  return (
    <div className="max-w-2xl mx-auto p-6">
      <h1 className="text-3xl font-bold text-center mb-6">Historial de Actividades</h1>

      <form 
        onSubmit={Busqueda}
        className="bg-white shadow-lg rounded-2xl p-6 space-y-4"
      >
        <div>
          <label className="block font-semibold mb-1">
            Tipo de historial:
          </label>

          <select 
            value={tipoInput}
            onChange={(e) => setTipoInput(e.target.value as 'conversiones' | 'subneteos' | '')}
            className="w-full p-2 border border-gray-300 rounded-lg focus:ring focus:ring-blue-300"
          >
            <option value="">Seleccionar tipo</option>
            <option value="conversiones">Conversiones</option>
            <option value="subneteos">Subneteos</option>
          </select>
        </div>
        
        <div className="flex flex-col gap-3">
          <button 
            type="submit" 
            disabled={!tipoInput || cargando}
            className="w-full bg-blue-600 text-white py-2 rounded-lg hover:bg-blue-700 disabled:bg-blue-300 transition"
          >
            {cargando ? 'Buscando...' : 'Buscar'}
          </button>

          <button
            type="button"
            onClick={limpiarResultados}
            className="w-full bg-gray-200 py-2 rounded-lg hover:bg-gray-300 transition"
          >
            Limpiar
          </button>

          <button
            type="button"
            onClick={Atras}
            className="w-full bg-gray-500 text-white py-2 rounded-lg hover:bg-gray-600 transition"
          >
            Atras
          </button>
        </div>
      </form>

      {/* ERROR */}
      {error && (
        <div className="mt-4 p-4 bg-red-100 text-red-600 rounded-lg shadow">
          <p>Error: {error}</p>
        </div>
      )}

      {/* Cargando */}
      {cargando && <p className="mt-4 text-center text-gray-600">Cargando...</p>}

      {/* RESULTADOS */}
      {!cargando && datos.length > 0 && (
        <div className="mt-6 bg-white shadow-lg rounded-2xl p-6">
          <h2 className="text-2xl font-bold mb-3">
            Resultados de {tipoSeleccionado}
          </h2>
          <p className="mb-4 text-gray-600">
            Total encontrados: {datos.length}
          </p>
          
          <div className="space-y-4">
            {datos.map((item: any) => {
              const tipo = String(item?.tipo ?? "").trim();

              return (
                <div 
                  key={item.id ?? crypto.randomUUID()} 
                  className="border-b pb-4"
                >
                  <h3 className="text-lg font-semibold mb-2">
                    {tipo} #{item.id}
                  </h3>

                  {(tipo === "Conversion" || tipo === "conversion") && renderConversion(item)}
                  {(tipo === "Subneteo" || tipo === "subneteo") && renderSubneteo(item)}

                  {tipo !== "Conversion" && tipo !== "conversion" &&
                   tipo !== "Subneteo" && tipo !== "subneteo" && (
                    <p className="text-gray-500">Tipo desconocido ({tipo})</p>
                  )}
                </div>
              );
            })}
          </div>
        </div>
      )}

      {/* SIN RESULTADOS */}
      {!cargando && !error && tipoSeleccionado && datos.length === 0 && (
        <p className="mt-4 text-center text-gray-500">
          No se encontraron resultados para {tipoSeleccionado}
        </p>
      )}
  
    </div>
  );
};

export default Page;