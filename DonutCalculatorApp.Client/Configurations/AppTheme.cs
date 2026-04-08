using MudBlazor;

namespace DonutCalculatorApp.Client.Configurations;

public static class AppTheme
{
    public static MudTheme Theme { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#C96A16",
            Secondary = "#255D7A",
            Tertiary = "#6F4E37",
            Background = "#F5F1EA",
            Surface = "#FFFDF9",
            AppbarBackground = "#FFF8EE",
            DrawerBackground = "#1D1712",
            DrawerText = "#F7EBDD",
            TextPrimary = "#261A12",
            TextSecondary = "#6A5A4F",
            Success = "#2E7D32",
            Warning = "#B26A00",
            Error = "#B3261E",
            Info = "#255D7A"
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#F0A04B",
            Secondary = "#7CB0C8",
            Tertiary = "#E5C39C",
            Background = "#15110D",
            Surface = "#211A14",
            AppbarBackground = "#1A140F",
            DrawerBackground = "#0F0C09",
            DrawerText = "#F8EDDF",
            TextPrimary = "#F8EDDF",
            TextSecondary = "#C9B7A5",
            Success = "#70D27F",
            Warning = "#F2B766",
            Error = "#FF8A80",
            Info = "#82C6E2"
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["'DM Sans'", "system-ui", "sans-serif"],
                FontSize = "0.95rem",
                FontWeight = "500",
                LineHeight = "1.6",
                LetterSpacing = "0"
            },
            H1 = new H1Typography
            {
                FontFamily = ["'Manrope'", "'DM Sans'", "sans-serif"],
                FontSize = "2.65rem",
                FontWeight = "800",
                LineHeight = "1.1",
                LetterSpacing = "-0.03em"
            },
            H2 = new H2Typography
            {
                FontFamily = ["'Manrope'", "'DM Sans'", "sans-serif"],
                FontSize = "2rem",
                FontWeight = "800",
                LineHeight = "1.15",
                LetterSpacing = "-0.02em"
            },
            H3 = new H3Typography
            {
                FontFamily = ["'Manrope'", "'DM Sans'", "sans-serif"],
                FontSize = "1.35rem",
                FontWeight = "700",
                LineHeight = "1.25"
            },
            Button = new ButtonTypography
            {
                FontFamily = ["'DM Sans'", "sans-serif"],
                FontWeight = "700",
                TextTransform = "none"
            }
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "18px"
        }
    };
}
