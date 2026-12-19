using System.Net;
using System.Text;

namespace GestorIncidentesTI.Services;

/// <summary>Una etiqueta de color (estado, prioridad, SLA), como los .badge del sitio.</summary>
public sealed record Chip(string Texto, string Color, string Fondo);

/// <summary>Contenido de un aviso por correo, independiente del HTML.</summary>
public sealed record Aviso(
    string Encabezado,
    string Titulo,
    IReadOnlyList<Chip> Chips,
    IReadOnlyList<(string Campo, string Valor)> Detalles,
    IReadOnlyList<(string Etiqueta, string Texto)> Notas,
    string? Enlace,
    string TextoBoton,
    string? Pie = null);

/// <summary>
/// HTML del correo con la paleta del tema claro de site.css. Estilos en línea
/// y maquetación con tablas: es lo único que respetan todos los clientes de correo.
/// Todo texto que viene del usuario se codifica (sin HTML inyectado).
/// </summary>
public static class PlantillaCorreo
{
    private const string Primario = "#0d9488";
    private const string PrimarioOscuro = "#0f766e";
    private const string Fondo = "#f4faf9";
    private const string Superficie = "#ffffff";
    private const string Superficie2 = "#e6f4f1";
    private const string Borde = "#cfe8e3";
    private const string ColorTexto = "#0f1e1c";
    private const string TextoSuave = "#45635d";
    private const string Fuente = "system-ui,-apple-system,'Segoe UI',Roboto,Arial,sans-serif";

    public static string Html(Aviso aviso)
    {
        var html = new StringBuilder();
        html.Append($"""
            <!doctype html><html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="color-scheme" content="light"><meta name="supported-color-schemes" content="light"><title>{E(aviso.Titulo)}</title></head>
            <body style="margin:0;padding:0;background:{Fondo};-webkit-text-size-adjust:100%;">
            <div style="display:none;max-height:0;overflow:hidden;opacity:0;color:transparent;">{E(aviso.Encabezado)}: {E(aviso.Titulo)}</div>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:{Fondo};padding:32px 12px;">
            <tr><td align="center">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:600px;background:{Superficie};border:1px solid {Borde};border-radius:14px;overflow:hidden;font-family:{Fuente};color:{ColorTexto};box-shadow:0 1px 2px rgba(15,30,28,.04),0 8px 24px rgba(15,30,28,.08);">
            <tr><td style="background:{Primario};padding:20px 32px;">
              <div style="font-size:13px;font-weight:600;letter-spacing:.04em;text-transform:uppercase;color:#ccfbf1;">{E(Portal.Nombre)}</div>
              <div style="font-size:15px;color:#ffffff;margin-top:2px;">{E(aviso.Encabezado)}</div>
            </td></tr>
            <tr><td style="padding:30px 32px 8px;">
              <h1 style="margin:0 0 12px;font-size:22px;line-height:1.3;font-weight:700;color:{ColorTexto};">{E(aviso.Titulo)}</h1>
            """);

        if (aviso.Chips.Count > 0)
        {
            html.Append("<div style=\"margin:0 0 4px;\">");
            foreach (var chip in aviso.Chips)
                html.Append($"<span style=\"display:inline-block;margin:0 6px 6px 0;padding:3px 10px;border-radius:999px;font-size:12px;font-weight:600;color:{chip.Color};background:{chip.Fondo};\">{E(chip.Texto)}</span>");
            html.Append("</div>");
        }

        html.Append($"""
            </td></tr>
            <tr><td style="padding:8px 32px 4px;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="border:1px solid {Borde};border-radius:10px;border-collapse:separate;">
            """);

        for (var i = 0; i < aviso.Detalles.Count; i++)
        {
            var (campo, valor) = aviso.Detalles[i];
            var separador = i == 0 ? "" : $"border-top:1px solid {Borde};";
            html.Append($"""
                <tr>
                  <td style="{separador}padding:10px 14px;width:38%;font-size:13px;color:{TextoSuave};vertical-align:top;">{E(campo)}</td>
                  <td style="{separador}padding:10px 14px;font-size:14px;font-weight:600;color:{ColorTexto};vertical-align:top;">{E(valor)}</td>
                </tr>
                """);
        }

        html.Append("</table></td></tr>");

        if (aviso.Notas.Count > 0)
        {
            html.Append($"""
                <tr><td style="padding:20px 32px 4px;">
                  <div style="font-size:13px;font-weight:600;letter-spacing:.04em;text-transform:uppercase;color:{PrimarioOscuro};margin-bottom:8px;">Notas</div>
                """);
            foreach (var (etiqueta, texto) in aviso.Notas)
            {
                html.Append($"""
                    <div style="background:{Superficie2};border-left:3px solid {Primario};border-radius:6px;padding:12px 14px;margin-bottom:10px;">
                      <div style="font-size:12px;color:{TextoSuave};margin-bottom:4px;">{E(etiqueta)}</div>
                      <div style="font-size:14px;line-height:1.55;color:{ColorTexto};">{ConSaltos(texto)}</div>
                    </div>
                    """);
            }
            html.Append("</td></tr>");
        }

        if (aviso.Enlace is not null)
        {
            html.Append($"""
                <tr><td style="padding:20px 32px 8px;">
                  <table role="presentation" cellpadding="0" cellspacing="0"><tr><td style="border-radius:10px;background:{Primario};">
                  <a href="{E(aviso.Enlace)}" style="display:inline-block;padding:12px 24px;font-family:{Fuente};font-size:15px;font-weight:600;line-height:1.2;color:#ffffff;text-decoration:none;border-radius:10px;">{E(aviso.TextoBoton)}</a>
                  </td></tr></table>
                  <p style="margin:12px 0 0;font-size:12px;line-height:1.5;color:{TextoSuave};word-break:break-all;">Si el botón no abre, copia este enlace en el navegador:<br><a href="{E(aviso.Enlace)}" style="color:{TextoSuave};">{E(aviso.Enlace)}</a></p>
                </td></tr>
                """);
        }

        html.Append($"""
            <tr><td style="padding:18px 32px 24px;border-top:1px solid {Borde};font-size:12px;line-height:1.6;color:{TextoSuave};">
              {E(aviso.Pie ?? $"Aviso automático del {Portal.Nombre}. Lo reciben quien hizo la gestión y los administradores.")}
            </td></tr>
            </table>
            </td></tr></table>
            </body></html>
            """);

        return html.ToString();
    }

    /// <summary>Versión en texto plano (mejora la entrega y la lectura en clientes simples).</summary>
    public static string Texto(Aviso aviso)
    {
        var texto = new StringBuilder();
        texto.AppendLine($"{Portal.Nombre} — {aviso.Encabezado}");
        texto.AppendLine();
        texto.AppendLine(aviso.Titulo);
        if (aviso.Chips.Count > 0) texto.AppendLine(string.Join(" · ", aviso.Chips.Select(c => c.Texto)));
        texto.AppendLine();
        foreach (var (campo, valor) in aviso.Detalles) texto.AppendLine($"{campo}: {valor}");
        if (aviso.Notas.Count > 0)
        {
            texto.AppendLine();
            texto.AppendLine("NOTAS");
            foreach (var (etiqueta, nota) in aviso.Notas)
            {
                texto.AppendLine($"{etiqueta}:");
                texto.AppendLine(nota);
                texto.AppendLine();
            }
        }
        if (aviso.Enlace is not null) texto.AppendLine($"{aviso.TextoBoton}: {aviso.Enlace}");
        return texto.ToString();
    }

    /// <summary>
    /// Mismo contenido para Telegram: solo admite negrita, cursiva y enlaces,
    /// y hasta 4.096 caracteres, así que va resumido y sin estilos.
    /// </summary>
    public static string Telegram(Aviso aviso)
    {
        var texto = new StringBuilder();
        texto.AppendLine($"🛠️ <b>{E(Portal.Nombre)}</b> · <i>{E(aviso.Encabezado)}</i>");
        texto.AppendLine();
        texto.AppendLine($"{IconoTelegram(aviso.Encabezado)} <b>{E(aviso.Titulo)}</b>");
        if (aviso.Chips.Count > 0) texto.AppendLine(string.Join(" · ", aviso.Chips.Select(c => $"<code>{E(c.Texto)}</code>")));
        if (aviso.Detalles.Count > 0)
        {
            texto.AppendLine();
            foreach (var (campo, valor) in aviso.Detalles) texto.AppendLine($"▸ <b>{E(campo)}:</b> {E(valor)}");
        }
        // Las notas van en bloques plegables y recortadas antes de escapar: el mensaje nunca se corta a media etiqueta.
        var espacio = 3600 - texto.Length;
        foreach (var (etiqueta, nota) in aviso.Notas)
        {
            var largo = Math.Min(800, espacio - etiqueta.Length - 80);
            if (largo < 80) break;
            var recorte = nota.Trim().Length > largo ? nota.Trim()[..largo] + "…" : nota.Trim();
            var bloque = $"\n📝 <b>{E(etiqueta)}</b>\n<blockquote expandable>{E(recorte)}</blockquote>";
            texto.AppendLine(bloque);
            espacio -= bloque.Length;
        }
        return texto.ToString().TrimEnd();
    }

    /// <summary>Ícono del aviso según su encabezado.</summary>
    private static string IconoTelegram(string encabezado)
    {
        var e = encabezado.ToLowerInvariant();
        if (e.Contains("proyecto")) return "📁";
        if (e.Contains("nuevo")) return "🆕";
        if (e.Contains("complet") || e.Contains("resuel") || e.Contains("cerr")) return "✅";
        if (e.Contains("escal") || e.Contains("vencid") || e.Contains("sla")) return "⏰";
        return "🔔";
    }

    private static string E(string texto) => WebUtility.HtmlEncode(texto);

    private static string ConSaltos(string texto) =>
        E(texto.Replace("\r\n", "\n").Trim()).Replace("\n", "<br>");
}
