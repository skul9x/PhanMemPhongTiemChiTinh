using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Aspose.Words.NS038
{
	// Token: 0x02000356 RID: 854
	internal class c00014b
	{
		// Token: 0x06001E4B RID: 7755 RVA: 0x000A42EC File Offset: 0x000A24EC
		private c00014b()
		{
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x000A42F4 File Offset: 0x000A24F4
		static c00014b()
		{
			c00014b.f0006c5.Add(enum00014d.f0000e3, EncoderValue.CompressionNone);
			c00014b.f0006c5.Add(enum00014d.f0006c9, EncoderValue.CompressionRle);
			c00014b.f0006c5.Add(enum00014d.f0006ca, EncoderValue.CompressionLZW);
			c00014b.f0006c5.Add(enum00014d.f0006cb, EncoderValue.CompressionCCITT3);
			c00014b.f0006c5.Add(enum00014d.f0006cc, EncoderValue.CompressionCCITT4);
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000A437C File Offset: 0x000A257C
		public static void m0003e3(Image p0, Stream p1, int p2)
		{
			ImageCodecInfo encoder = c00014b.m0003e9(ImageFormat.Jpeg);
			EncoderParameters encoderParameters = new EncoderParameters();
			encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)p2);
			p0.Save(p1, encoder, encoderParameters);
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000A43B8 File Offset: 0x000A25B8
		public static c00014c m0003e4(Image p0, Stream p1, enum00014d p2, bool p3)
		{
			if (c00014b.m0003ea(p2) && p0.PixelFormat != PixelFormat.Format1bppIndexed)
			{
				p0 = c000154.m0003f6((Bitmap)p0);
			}
			EncoderParameters encoderParameters = c00014b.m0003e7(p2, p3);
			ImageCodecInfo encoder = c00014b.m0003e9(ImageFormat.Tiff);
			p0.Save(p1, encoder, encoderParameters);
			return new c00014c
			{
				p0000bd = p0,
				p0000be = p2,
				p0000bf = encoderParameters
			};
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000A4424 File Offset: 0x000A2624
		public static void m0003e5(Image p0, c00014c p1)
		{
			if (c00014b.m0003ea(p1.p0000be) && p0.PixelFormat != PixelFormat.Format1bppIndexed)
			{
				p0 = c000154.m0003f6((Bitmap)p0);
			}
			p1.p0000bf.Param[0] = new EncoderParameter(p1.p0000bf.Param[0].Encoder, 23L);
			p1.p0000bd.SaveAdd(p0, p1.p0000bf);
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x000A4498 File Offset: 0x000A2698
		public static void m0003e6(c00014c p0)
		{
			p0.p0000bf.Param[0] = new EncoderParameter(p0.p0000bf.Param[0].Encoder, 20L);
			p0.p0000bd.SaveAdd(p0.p0000bf);
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000A44D8 File Offset: 0x000A26D8
		private static EncoderParameters m0003e7(enum00014d p0, bool p1)
		{
			EncoderParameter encoderParameter = new EncoderParameter(Encoder.Compression, (long)c00014b.m0003e8(p0));
			if (p1)
			{
				EncoderParameters encoderParameters = new EncoderParameters(2);
				encoderParameters.Param[0] = new EncoderParameter(Encoder.SaveFlag, 18L);
				encoderParameters.Param[1] = encoderParameter;
				return encoderParameters;
			}
			EncoderParameters encoderParameters2 = new EncoderParameters();
			encoderParameters2.Param[0] = encoderParameter;
			return encoderParameters2;
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x000A4534 File Offset: 0x000A2734
		private static EncoderValue m0003e8(enum00014d p0)
		{
			return (EncoderValue)c00014b.f0006c5[p0];
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x000A454C File Offset: 0x000A274C
		private static ImageCodecInfo m0003e9(ImageFormat p0)
		{
			ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
			for (int i = 0; i < imageEncoders.Length; i++)
			{
				if (imageEncoders[i].FormatID == p0.Guid)
				{
					return imageEncoders[i];
				}
			}
			throw new ArgumentException(string.Intern("Cannot find a codec for ") + p0 + ".");
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x000A45A4 File Offset: 0x000A27A4
		private static bool m0003ea(enum00014d p0)
		{
			switch (p0)
			{
			case enum00014d.f0006c9:
			case enum00014d.f0006cb:
			case enum00014d.f0006cc:
				return true;
			}
			return false;
		}

		// Token: 0x040019BE RID: 6590
		private static readonly Hashtable f0006c5 = new Hashtable();
	}
}
