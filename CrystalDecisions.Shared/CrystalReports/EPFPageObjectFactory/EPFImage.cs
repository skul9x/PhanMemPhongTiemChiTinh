using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E4 RID: 484
	internal class EPFImage
	{
		// Token: 0x06000A74 RID: 2676
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int GetDC(int hWnd);

		// Token: 0x06000A75 RID: 2677
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern int ReleaseDC(int hWnd, int hDC);

		// Token: 0x06000A76 RID: 2678
		[DllImport("gdi32", CharSet = CharSet.Auto, ExactSpelling = true)]
		private unsafe static extern IntPtr CreateDIBitmap(int hDC, BITMAPINFOHEADER* pbmih, int fdwInit, byte* pbits, byte* bmi, int fuUsage);

		// Token: 0x06000A77 RID: 2679
		[DllImport("gdi32", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern bool DeleteObject(IntPtr hObject);

		// Token: 0x06000A78 RID: 2680 RVA: 0x00027341 File Offset: 0x00026341
		internal EPFImage()
		{
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00027364 File Offset: 0x00026364
		internal int Index
		{
			get
			{
				return this.m_Index;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x0002737C File Offset: 0x0002637C
		internal Bitmap bitmap
		{
			get
			{
				return this.m_bitmap;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00027394 File Offset: 0x00026394
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x000273AC File Offset: 0x000263AC
		internal object PictureData
		{
			get
			{
				return this.m_PictureData;
			}
			set
			{
				this.m_PictureData = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000273B8 File Offset: 0x000263B8
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x000273D0 File Offset: 0x000263D0
		internal ImageFormat ImageFormatType
		{
			get
			{
				return this.m_ImageFormatType;
			}
			set
			{
				this.m_ImageFormatType = value;
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000273DC File Offset: 0x000263DC
		internal unsafe int bitmap_NumColors(BITMAPINFOHEADER* pbmih)
		{
			int num = pbmih->biClrUsed;
			int result;
			if (num != 0)
			{
				result = num;
			}
			else
			{
				int biBitCount = (int)pbmih->biBitCount;
				int num2 = biBitCount;
				if (num2 != 1)
				{
					if (num2 != 4)
					{
						if (num2 != 8)
						{
							num = 0;
						}
						else
						{
							num = 256;
						}
					}
					else
					{
						num = 16;
					}
				}
				else
				{
					num = 2;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00027434 File Offset: 0x00026434
		private unsafe int getBitmapBitsOffset(byte[] buffer)
		{
			int result;
			fixed (byte* ptr = &buffer[0])
			{
				BITMAPINFOHEADER* ptr2 = (BITMAPINFOHEADER*)ptr;
				result = sizeof(BITMAPFILEHEADER) + ptr2->biSize + this.bitmap_NumColors(ptr2) * 4;
			}
			return result;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00027470 File Offset: 0x00026470
		internal BITMAPFILEHEADER createBitmapFileHeader(byte[] buffer)
		{
			return new BITMAPFILEHEADER
			{
				bfType = 19778,
				bfSize = buffer.Length + sizeof(BITMAPFILEHEADER),
				bfReserved1 = 0,
				bfReserved2 = 0,
				bfOffBits = this.getBitmapBitsOffset(buffer)
			};
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000274C8 File Offset: 0x000264C8
		internal bool load(TSLVReader tslvReader, TSLVHeaderData headerData, ImageFormat imageType)
		{
			this.m_ImageFormatType = imageType;
			bool flag = false;
			this.m_Index = (int)tslvReader.Read8_16(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				int blockSize = headerData.byteValueLength - ((this.m_Index > 127) ? 2 : 1);
				flag = this.loadImage(tslvReader, blockSize);
				if (flag)
				{
					result = flag;
				}
				else
				{
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0002752C File Offset: 0x0002652C
		protected virtual bool loadImage(TSLVReader tslvReader, int blockSize)
		{
			bool flag = false;
			byte[] buffer = new byte[blockSize];
			buffer = tslvReader.ReadBlock(blockSize, ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				BITMAPFILEHEADER bitmapfileheader = this.createBitmapFileHeader(buffer);
				MemoryStream memoryStream = new MemoryStream();
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(bitmapfileheader.bfType);
				binaryWriter.Write(bitmapfileheader.bfSize);
				binaryWriter.Write(bitmapfileheader.bfReserved1);
				binaryWriter.Write(bitmapfileheader.bfReserved2);
				binaryWriter.Write(bitmapfileheader.bfOffBits);
				binaryWriter.Write(buffer);
				try
				{
					this.m_bitmap = new Bitmap(memoryStream);
				}
				catch
				{
				}
				result = flag;
			}
			return result;
		}

		// Token: 0x04001156 RID: 4438
		internal const int CBM_INIT = 4;

		// Token: 0x04001157 RID: 4439
		internal const int DIB_RGB_COLORS = 0;

		// Token: 0x04001158 RID: 4440
		internal const int DIB_PAL_COLORS = 1;

		// Token: 0x04001159 RID: 4441
		protected ImageFormat m_ImageFormatType = ImageFormat.DIBImage;

		// Token: 0x0400115A RID: 4442
		protected Bitmap m_bitmap = null;

		// Token: 0x0400115B RID: 4443
		protected object m_PictureData = null;

		// Token: 0x0400115C RID: 4444
		private int m_Index;
	}
}
