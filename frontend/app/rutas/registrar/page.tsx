"use client"
import React from 'react'
import useNavegacion from "../../navegacion/Navegacion";
import useRegistroHook from "../../hooks/useRegistroHook"

const Page = () => {
    const { AtrasRegistro } = useNavegacion();
    const { Alias, Nombre, Apellido, Correo, Password, ConfirmacionPassword, setAlias, setNombre, setApellido, setCorreo, setPassword, setConfirmacionPassword, Registro } = useRegistroHook();

    return (
        <div className="min-h-screen flex flex-col justify-center items-center bg-gray-50">
            <div className="w-full max-w-md bg-white p-8 rounded-lg shadow-md">
                <h1 className="text-2xl font-bold text-center text-gray-800 mb-6">Registrarse</h1>
                
                <form onSubmit={Registro} className="space-y-4">
                    <input 
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                        placeholder="Alias" 
                        value={Alias} 
                        onChange={e => setAlias(e.target.value)} 
                        required
                    />
                    
                    <input 
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                        placeholder="Nombre" 
                        value={Nombre} 
                        onChange={e => setNombre(e.target.value)} 
                        required
                    />
                    
                    <input 
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                        placeholder="Apellido" 
                        value={Apellido} 
                        onChange={e => setApellido(e.target.value)} 
                        required
                    />
                    
                    <input 
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                        placeholder="Correo" 
                        type="email" 
                        value={Correo} 
                        onChange={e => setCorreo(e.target.value)} 
                        required
                    />
                    
                    <input 
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                        placeholder="Password" 
                        type="password" 
                        value={Password} 
                        onChange={e => setPassword(e.target.value)} 
                        required
                    />
                    
                    <input 
                        className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                        placeholder="Confirmar Password" 
                        type="password" 
                        value={ConfirmacionPassword} 
                        onChange={e => setConfirmacionPassword(e.target.value)} 
                        required
                    />
                    
                    <div className="flex space-x-4 pt-4">
                        <button 
                            type="button" 
                            onClick={AtrasRegistro}
                            className="w-1/3 bg-black text-white py-2 px-4 rounded-md hover:bg-gray-800 transition duration-200"
                        >
                            Atrás
                        </button>
                        
                        <button 
                            type="submit"
                            className="w-2/3 bg-blue-600 text-white py-2 px-4 rounded-md hover:bg-blue-700 transition duration-200"
                        >
                            Enviar
                        </button>
                    </div>
                </form>
            </div>
        </div>
    )
}

export default Page


