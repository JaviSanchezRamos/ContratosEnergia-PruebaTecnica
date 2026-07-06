# Prueba Técnica - Gestión de Contratos de Energía

## Descripción

Aplicación web desarrollada con ASP.NET Core MVC para gestionar contratos de energía utilizando una lista de datos en memoria, tal y como se especifica en los requisitos de la prueba.

La aplicación permite visualizar, crear, editar y eliminar contratos, además de buscar y filtrar la información sin necesidad de recargar la página.

---

## Tecnologías utilizadas

- ASP.NET Core MVC
- C#
- HTML
- CSS
- Bootstrap 5
- JavaScript

---

## Funcionalidades implementadas

### Gestión de contratos
- Listado de contratos
- Crear contrato
- Editar contrato
- Eliminar contrato con confirmación

### Búsqueda y filtros
- Búsqueda por nombre del cliente en tiempo real
- Filtro por tipo de cliente
- Filtro por rango de potencia
- Filtro por rango de fechas

### Paginación
- 5 registros por página
- Botón Anterior
- Botón Siguiente
- Indicador de página actual

### Validaciones
- Nombre obligatorio
- Tipo de cliente obligatorio
- Potencia mayor que 0
- Fecha de inicio obligatoria

---

## Decisiones técnicas

- Se ha utilizado una lista estática (`List<Contrato>`) para almacenar los datos, ya que la prueba no requería una base de datos.
- La búsqueda, los filtros y la paginación se realizan en el cliente mediante JavaScript para evitar recargar la página.
- Se ha utilizado el patrón MVC para separar la lógica del controlador, el modelo y las vistas.
- Bootstrap se ha utilizado para construir una interfaz sencilla.

---

## Cómo ejecutar el proyecto

### Requisitos

- .NET SDK instalado.
- Visual Studio Code.

### Pasos

1. Abrir la carpeta del proyecto con Visual Studio Code.

2. Abrir una terminal en la raíz del proyecto.

3. Restaurar las dependencias ejecutando:

```bash
dotnet restore
```

4. Iniciar la aplicación con:

```bash
dotnet run
```

O, si se prefiere trabajar con recarga automática durante el desarrollo:

```bash
dotnet watch run
```

5. Una vez iniciada la aplicación, la terminal mostrará una dirección similar a:

```
https://localhost:5001
```

o

```
http://localhost:5000
```

Abrir esa dirección en el navegador.

6. Se mostrará la página principal de la aplicación. Desde ella, pulsar el botón **"Acceder a la gestión de contratos"** para entrar en el listado.

7. Desde el listado se pueden probar todas las funcionalidades implementadas:

- Crear un contrato.
- Editar un contrato.
- Eliminar un contrato.
- Buscar contratos por nombre.
- Filtrar por tipo de cliente.
- Filtrar por rango de potencia.
- Filtrar por rango de fechas.
- Navegar entre páginas mediante la paginación.

