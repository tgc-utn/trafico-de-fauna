namespace Trafico.De.Fauna.Model
{
    /// <summary>
    ///     Formas de mostrar la ventana del juego
    /// </summary>
    public enum WindowMode
    {
        /// <summary>
        ///     Ventana sin bordes de 1024x600, como el original
        /// </summary>
        Original,

        /// <summary>
        ///     Ventana de 1024x600 con barra de titulo, para moverla y minimizarla
        /// </summary>
        Window,

        /// <summary>
        ///     Ventana sin bordes que cubre todo el monitor
        /// </summary>
        FullScreen
    }
}
