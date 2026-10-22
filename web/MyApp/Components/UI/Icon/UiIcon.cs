namespace MyApp.Components.UI;

/// <summary>
/// Iconos disponibles para <c>Icon</c>. Los dibuja el propio componente,
/// asi que agregar uno nuevo es agregar un <c>case</c> en <c>Icon.razor</c>.
/// Trazados lineales de 2 px, inspired en Feather, que se heredan de
/// <c>Feather</c> (MIT).
/// </summary>
public enum UiIcon
{
    /// <summary>Inicio.</summary>
    Home,
    /// <summary>Ubicacion en un mapa.</summary>
    Pin,
    /// <summary>Calendario.</summary>
    Calendar,
    /// <summary>Persona.</summary>
    User,
    /// <summary>Correo.</summary>
    Mail,
    /// <summary>Lista.</summary>
    List,
    /// <summary>Agregar.</summary>
    Plus,
    /// <summary>Filtros y ajustes de vista.</summary>
    Sliders,
    /// <summary>Confirmado.</summary>
    Check,
    /// <summary>Informacion.</summary>
    Info,
    /// <summary>Camara / captura.</summary>
    Camera,
    /// <summary>Deshacer / revertir.</summary>
    Undo,
    /// <summary>Compartir.</summary>
    Share,
    /// <summary>Conversacion.</summary>
    Chat,
    /// <summary>Herramienta.</summary>
    Tool,
    /// <summary>Edificio.</summary>
    Building,
    /// <summary>Reloj / hora.</summary>
    Clock,
    /// <summary>Carnet o documento de identidad.</summary>
    IdCard,
    /// <summary>Menu hamburguesa.</summary>
    Menu,
    /// <summary>Cerrar.</summary>
    Close,
    /// <summary>Advertencia.</summary>
    Alert,
    /// <summary>Confirmado con circulo.</summary>
    CheckCircle,
    /// <summary>Avisos.</summary>
    Bell,
    /// <summary>Chevron a la derecha.</summary>
    ChevronRight,
    /// <summary>Chevron hacia abajo.</summary>
    ChevronDown,
    /// <summary>Volver atras.</summary>
    ArrowLeft,
    /// <summary>Subir archivo.</summary>
    Upload,
    /// <summary>Buscar.</summary>
    Search,
    /// <summary>Configuracion.</summary>
    Settings,
    /// <summary>Cerrar sesion.</summary>
    SignOut,
    /// <summary>Imagen.</summary>
    Image,
    /// <summary>Apuntar la posicion exacta del dispositivo.</summary>
    Crosshair,
    /// <summary>Sol / modo claro.</summary>
    Sun,
    /// <summary>Luna / modo oscuro.</summary>
    Moon,
    /// <summary>Enviar.</summary>
    Send,
    /// <summary>Eliminar.</summary>
    Trash,
}