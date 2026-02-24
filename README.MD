\# Banco Finandina - Prueba Api







API desarrollada con Clean Architecture implementando:



\- CQRS con MediatR

\- Manejo global de excepciones

\- Versionado de API

\- Swagger

\- Sincronización con API externa (api-colombia)







&nbsp;Sincronización Externa Api api-colombia



-POST /api/v1/Regions/sync

Sincroniza todas las regiones desde la API externa.



-POST /api/v1/Regions/sync/{id}

Sincroniza una región específica.





🗄 Base de Datos



Tabla Regions:

\- Id (Identity)

\- ExternalId

\- Name

\- Description

\- State

\- Created

\- LastModified







Ejecución



1\. Configurar cadena de conexión en appsettings.json

2\. Ejecutar script de base de datos

3\. Ejecutar WebApi

4\. Probar desde Swagger







👨‍💻 Autor

Alexander Cuellar Murcia 

