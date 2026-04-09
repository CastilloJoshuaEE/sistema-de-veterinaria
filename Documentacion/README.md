## Instalación y configuración

### 1. Clonar el repositorio

```bash
git clone <URL_DEL_REPOSITORIO>
```

### 2. Configurar la base de datos

1. Abre **SQL Server Management Studio (SSMS)**.
2. Ejecuta el script SQL ubicado en la raíz del proyecto proyecto_veterinaria/BaseDatos, en orden númerico:

   ![1775761227199](image/Instalacion/1775761227199.png)

Estos script se encargará de:

- Crear la base de datos `DB_VidaAnimal`
- Crear las tablas necesarias
- Crear los procedimientos almacenados, etc.

3. Verifica que el nombre del servidor configurado en la cadena de conexión sea el correcto.

### 3. Configurar la Cadena de Conexión

1. Navega al archivo:

```
CapaDatos/SQL/ConnectionDB.cs
```

2. Modifica la variable `cadena_conexion` con los datos de tu servidor SQL Server:

```csharp
public static string cadena_conexion = "server=TU_SERVIDOR; database=DB_VidaAnimal; Integrated Security=true";
```

 Ejemplo:

```csharp
public static string cadena_conexion = "server=DESKTOP-123ABC; database=DB_VidaAnimal; Integrated Security=true";
```

Si utilizas autenticación SQL Server:

```csharp
public static string cadena_conexion = "server=TU_SERVIDOR; database=DB_VidaAnimal; User Id=usuario; Password=contraseña;";
```

### 4. Compilar y Ejecutar el Proyecto

1. Abre el archivo de la solución (`.sln`) en **Visual Studio**.
2. Compila la solución:
   - Menú **Build > Build Solution**
   - O presiona **Ctrl + Shift + B**
3. Ejecuta el proyecto:
   - **F5** (modo depuración)
   - O **Ctrl + F5** (sin depuración)

## Credenciales de Acceso por Defecto

Por defecto estos son los
usuarios registrados previamente en la base de datos para hacer login:

| Usuario | Contraseña  | Correo                                         | Rol           |
| ------- | ------------ | ---------------------------------------------- | ------------- |
| JUAN    | 1234segura1  | [juan@email.com](mailto:juan@email.com)           | ADMINISTRADOR |
| MARCO   | 1234marco2   | [marco@email.com](mailto:marco@email.com)         | ADMINISTRADOR |
| MALCOLM | 1234MALCOLM3 | [malcolm@hotmail.com](mailto:malcolm@hotmail.com) | ADMINISTRADOR |

> Puedes crear un nuevo usuario desde la pantalla de inicio de sesión si lo prefieres.



## Vídeo demostrativo

https://drive.google.com/file/d/1yP-vFNgB0B-K5DkbvxiZuLK2HUvawmoO/view?usp=sharing
