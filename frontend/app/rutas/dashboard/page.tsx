//app/rutas/dashboard/page.tsx
"use client"
import useDashboardHook from "../../hooks/useDashboardHook";
import useNavegacion from "../../navegacion/Navegacion";

const DashboardPage = () => {
  const { mensaje, error, loading } = useDashboardHook();
  const { Perfil,Actualizar,Convertir,Subneteo,Buscar,Borrar,LogOut } = useNavegacion();

  if (loading) return <p className="text-center mt-10 text-gray-600">Cargando...</p>;
  if (error) return <p className="text-center mt-10 text-red-600">Error: {error}</p>;
  if (!mensaje) return null;

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
      <div className="w-full max-w-md bg-white shadow-md rounded-xl p-6">

        <h1 className="text-2xl font-semibold text-gray-800 text-center mb-6">
          {mensaje}
        </h1>

        <div className="flex flex-col space-y-3">

          <button
            type="button"
            onClick={Perfil}
            disabled={loading}
            className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
          >
            Perfil
          </button>

          <button
            type="button"
            onClick={Actualizar}
            disabled={loading}
           className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
          >
            Actualizar
          </button>

          <button
            type="button"
            onClick={Convertir}
            disabled={loading}
           className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
          >
            Convertir
          </button>

          <button
            type="button"
            onClick={Subneteo}
            disabled={loading}
            className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
          >
            Subneteo
          </button>

          <button
            type="button"
            onClick={Buscar}
            disabled={loading}
           className="w-full py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
          >
            Buscar
          </button>

          <button
            type="button"
            onClick={Borrar}
            disabled={loading}
            className="w-full py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 transition"
          >
            Borrar Cuenta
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

export default DashboardPage;
