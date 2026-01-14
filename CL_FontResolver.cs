using PdfSharp.Fonts;
using System;
using System.IO;

public class CustomFontResolver : IFontResolver
{
    public static readonly CustomFontResolver Instance = new CustomFontResolver();

    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
        {
            return new FontResolverInfo("Arial-Regular");
        }

        return null; // fallback
    }

    public byte[] GetFont(string faceName)
    {
        switch (faceName)
        {
            case "Arial-Regular":
                return File.ReadAllBytes(@"C:\Windows\Fonts\arial.ttf");

            default:
                throw new InvalidOperationException("Font not found: " + faceName);
        }
    }

}