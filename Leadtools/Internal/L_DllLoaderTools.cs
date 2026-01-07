using System;
using System.Globalization;
using System.IO;

namespace Leadtools.Internal
{
	// Token: 0x020002FA RID: 762
	internal static class L_DllLoaderTools
	{
		// Token: 0x06000CC6 RID: 3270 RVA: 0x0001E7B8 File Offset: 0x0001DBB8
		public static string BuildCodecObjectName(string dllName)
		{
			if (dllName.StartsWith("Leadtools.Mrc"))
			{
				return "Leadtools.Codecs.Sgm.SgmCodec";
			}
			if (dllName.StartsWith("Leadtools.Dicom"))
			{
				return "Leadtools.Codecs.Dic.DicCodec";
			}
			if (dllName.StartsWith("Leadtools.Jpeg2000"))
			{
				return "Leadtools.Codecs.Jp2.Jp2Codec";
			}
			string text = dllName.Replace("Leadtools.Codecs.", "");
			if (text.EndsWith(".dll", StringComparison.InvariantCultureIgnoreCase))
			{
				text = Path.ChangeExtension(text, null);
			}
			object[] args = new object[]
			{
				text
			};
			return string.Format(CultureInfo.CurrentCulture, "Leadtools.Codecs.{0}.{0}Codec", args);
		}
	}
}
