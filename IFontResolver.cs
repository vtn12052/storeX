using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PdfSharp.Fonts;
using System.IO;


namespace storeX
{
    public class IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
            {
                if (isBold && isItalic)
                    return new FontResolverInfo("Arial-BoldItalic");
                if (isBold)
                    return new FontResolverInfo("Arial-Bold");
                if (isItalic)
                    return new FontResolverInfo("Arial-Italic");
                return new FontResolverInfo("Arial-Regular");
            }

            return null; // fallback
        }

        public byte[] GetFont(string faceName)
        {
            switch (faceName)
            {
                case "Arial-Regular":
                    return File.ReadAllBytes("Fonts/arial.ttf");
                case "Arial-Bold":
                    return File.ReadAllBytes("Fonts/arialbd.ttf");
                case "Arial-Italic":
                    return File.ReadAllBytes("Fonts/ariali.ttf");
                case "Arial-BoldItalic":
                    return File.ReadAllBytes("Fonts/arialbi.ttf");
                default:
                    throw new InvalidOperationException("Font not found: " + faceName);
            }
        }
    }
}
