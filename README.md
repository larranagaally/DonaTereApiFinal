ProyectoAPIDoñaTere

Doña Tere - Sistema de Gestión y Pedidos

Integrantes del Equipo
Emily Charlotte Ortega Davila
Angel Antonio Larrañaga Reyes

Configuración del Dev Tunnel en DonaTereApp (Cliente)

1. Inicia la Web API DoñaTereApi desde Visual Studio con un Dev Tunnel activo en modo público.
2. Copia la URL pública que genera Visual Studio (por ejemplo, https://xxxxxx.devtunnels.ms/).
3. En el proyecto DonaTereApp, abre DonaTereApp/Services/Api.cs y cambia la constante BaseUrl por la URL de tu túnel, terminando en /api/:

   public const string BaseUrl = "https://tu-tunel.devtunnels.ms/api/";

Todas las pantallas de la app usan ese mismo cliente HTTP, así que este es el único cambio necesario.
