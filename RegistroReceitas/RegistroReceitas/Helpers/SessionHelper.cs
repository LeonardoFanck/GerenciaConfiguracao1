namespace RegistroReceitas.Helpers;

public static class SessionHelper
{
    public const string UsuarioId = "UsuarioId";
    public const string UsuarioNome = "UsuarioNome";

    public static bool EstaLogado(this ISession accessor)
        => accessor.GetString(UsuarioId) != null;

    public static string GetNome(this ISession accessor)
        => accessor.GetString(UsuarioNome) ?? string.Empty;
}