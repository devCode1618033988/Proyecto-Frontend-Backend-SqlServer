// custom hook: useSubneteo.ts
import { useState } from "react";

export function useSubneteo() {
  const [data, setData] = useState<any>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const crearSubneteo = async (payload: any) => {
    try {
      setLoading(true);
      setError(null);

      const res = await fetch("http://localhost:5100/luznet/edu/subneteo", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${localStorage.getItem("token")}`,
        },
        body: JSON.stringify(payload),
      });

      if (!res.ok) {
        const errData = await res.json();
        throw new Error(errData?.message || "Error al procesar");
      }

      const result = await res.json();
      setData(result);
    } catch (err: any) {
      setError(err.message || "Error al procesar");
    } finally {
      setLoading(false);
    }
  };

  return { data, loading, error, crearSubneteo };
}