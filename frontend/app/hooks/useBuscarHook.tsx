// hooks/useBusqueda.ts
"use client"
import { useState, useCallback } from 'react';

interface Conversion {
  id: number;  // ← minúscula
  tipo: "Conversion" | "conversion";  // ← minúscula, agrega ambas opciones
  cantidad: number;  // ← minúscula
  unidadOriginal: string;  // ← minúscula
  unidadAConvertir: string;  // ← minúscula
  resultado: string;  // ← minúscula
}
interface Subneteo {
  id: number;  // ← minúscula
  tipo: "Subneteo" | "subneteo";  // ← minúscula, agrega ambas opciones
  ip: string;  // ← minúscula
  cidr: number;  // ← minúscula
  host: number;  // ← minúscula
  broadcast: string;  // ← minúscula
  rangoNumericoIpUsables: string;  // ← minúscula
}

type HistorialItem = Conversion | Subneteo;

interface BusquedaState {
  datos: HistorialItem[];
  cargando: boolean;
  error: string | null;
  tipoSeleccionado: 'conversiones' | 'subneteos' | '';
}

export const useBuscarHook = () => {
  const [state, setState] = useState<BusquedaState>({
    datos: [],
    cargando: false,
    error: null,
    tipoSeleccionado: '',
  });

  const buscarHistorial = useCallback(async (tipo: 'conversiones' | 'subneteos') => {
    setState(prev => ({
      ...prev,
      cargando: true,
      error: null,
      tipoSeleccionado: tipo
    }));

    try {
      const token = localStorage.getItem('token'); 
      
      if (!token) {
        throw new Error('No hay token de autenticación');
      }

      const response = await fetch(`http://localhost:5100/luznet/edu/buscar?tipo=${tipo}`, {
        method: 'GET',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });

      if (!response.ok) {
        if (response.status === 403) {
          throw new Error('Acceso denegado. Token inválido o expirado.');
        }
        if (response.status === 404) {
          throw new Error('No se encontraron registros para este tipo.');
        }
        throw new Error(`Error ${response.status}: ${response.statusText}`);
      }

      const data = await response.json();
      
      // AGREGAR ESTO PARA DEPURAR
      console.log("Datos recibidos del backend:", data);
      if (data.length > 0) {
        console.log("Primer item recibido:", data[0]);
        console.log("Tipo del primer item:", data[0]?.Tipo);
      }
      
      setState(prev => ({
        ...prev,
        datos: data,
        cargando: false
      }));

    } catch (error) {
      setState(prev => ({
        ...prev,
        error: error instanceof Error ? error.message : 'Error desconocido',
        cargando: false,
        datos: []
      }));
    }
  }, []);

  const limpiarResultados = useCallback(() => {
    setState({
      datos: [],
      cargando: false,
      error: null,
      tipoSeleccionado: ''
    });
  }, []);

  return {
    ...state,
    buscarHistorial,
    limpiarResultados
  };
};