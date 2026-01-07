using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000004 RID: 4
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class GridEXWatermarkImage : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000033 RID: 51 RVA: 0x0000334A File Offset: 0x0000154A
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000034 RID: 52 RVA: 0x0000334D File Offset: 0x0000154D
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00003350 File Offset: 0x00001550
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003354 File Offset: 0x00001554
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), 76);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓊᓜᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓊᓜᓑᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (WashMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓊᓜᓑᒶᓘᓍᓎ"), typeof(WashMode), WashMode.System);
			this.a = (ContentAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗ"), typeof(ContentAlignment), ContentAlignment.BottomRight);
			this.c();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000034A0 File Offset: 0x000016A0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != 76)
			{
				info.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != ContentAlignment.BottomRight)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗ"), this.a);
			}
			if (this.ShouldSerializeMaskColor())
			{
				info.AddValue(global::a.a("ᒶᓊᓜᓔᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.ShouldSerializeSize())
			{
				info.AddValue(global::a.a("ᒼᓒᓣᓎ"), this.a);
			}
			if (this.ShouldSerializeWashColor())
			{
				info.AddValue(global::a.a("ᓀᓊᓜᓑᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != WashMode.System)
			{
				info.AddValue(global::a.a("ᓀᓊᓜᓑᒶᓘᓍᓎ"), this.a);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000035A4 File Offset: 0x000017A4
		internal GridEXWatermarkImage(GridEX grid)
		{
			this.a = grid;
			if (this.a != null)
			{
				this.a.SystemColorsChanged += this.a;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003611 File Offset: 0x00001811
		internal void a()
		{
			if (this.a != null)
			{
				this.a.SystemColorsChanged -= this.a;
				this.a = null;
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003639 File Offset: 0x00001839
		private void a(object A_1, EventArgs A_2)
		{
			this.c();
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00003641 File Offset: 0x00001841
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00003649 File Offset: 0x00001849
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("The System.Drawing.Image object to use as watermark.")]
		public Image Image
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.c();
					this.b();
				}
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003667 File Offset: 0x00001867
		// (set) Token: 0x0600003E RID: 62 RVA: 0x0000366F File Offset: 0x0000186F
		[Description("Indicates the size of the image.")]
		public Size Size
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000368C File Offset: 0x0000188C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000036AC File Offset: 0x000018AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSize()
		{
			this.Size = Size.Empty;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000036B9 File Offset: 0x000018B9
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000036C1 File Offset: 0x000018C1
		[DefaultValue(ContentAlignment.BottomRight)]
		[Description("Indicates the alignment of the image on the control.")]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000036D9 File Offset: 0x000018D9
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000036E1 File Offset: 0x000018E1
		[DefaultValue(WashMode.System)]
		[Description("Determines which color to use to wash the image")]
		public WashMode WashMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(WashMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.c();
					this.b();
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000045 RID: 69 RVA: 0x0000371C File Offset: 0x0000191C
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00003724 File Offset: 0x00001924
		[Description("Indicates the alpha component that is applied when drawing the image.")]
		[DefaultValue(76)]
		public int Alpha
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0000374E File Offset: 0x0000194E
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003756 File Offset: 0x00001956
		[Description("Indicates the color to apply to the image when WashMode is UseWashColor")]
		public Color WashColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.c();
					this.b();
				}
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003779 File Offset: 0x00001979
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWashColor()
		{
			return !this.a.Equals(Color.Empty);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003799 File Offset: 0x00001999
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWashColor()
		{
			this.WashColor = Color.Empty;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000037A6 File Offset: 0x000019A6
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000037AE File Offset: 0x000019AE
		[Description("Indicates the color to treat as transparent.")]
		public Color MaskColor
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.c();
					this.b();
				}
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000037D1 File Offset: 0x000019D1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaskColor()
		{
			return !this.b.Equals(Color.Empty);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000037F1 File Offset: 0x000019F1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaskColor()
		{
			this.MaskColor = Color.Empty;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000037FE File Offset: 0x000019FE
		private void b()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003814 File Offset: 0x00001A14
		internal void a(Graphics A_1, Rectangle A_2)
		{
			if (this.a == null || this.a == 0)
			{
				return;
			}
			Size size = this.a;
			if (size == Size.Empty)
			{
				size = this.a.Size;
			}
			if (size.Width == 0 || size.Height == 0)
			{
				return;
			}
			Image image = this.a;
			if (this.a != null)
			{
				image = this.a;
			}
			ImageAttributes imageAttributes = new ImageAttributes();
			float num = (float)this.a / 255f;
			float[][] array = new float[5][];
			float[][] array2 = array;
			int num2 = 0;
			float[] array3 = new float[5];
			array3[0] = 1f;
			array2[num2] = array3;
			float[][] array4 = array;
			int num3 = 1;
			float[] array5 = new float[5];
			array5[1] = 1f;
			array4[num3] = array5;
			float[][] array6 = array;
			int num4 = 2;
			float[] array7 = new float[5];
			array7[2] = 1f;
			array6[num4] = array7;
			float[][] array8 = array;
			int num5 = 3;
			float[] array9 = new float[5];
			array9[3] = num;
			array8[num5] = array9;
			array[4] = new float[]
			{
				0f,
				0f,
				0f,
				0f,
				1f
			};
			float[][] newColorMatrix = array;
			ColorMatrix newColorMatrix2 = new ColorMatrix(newColorMatrix);
			imageAttributes.SetColorMatrix(newColorMatrix2, ColorMatrixFlag.Default);
			Rectangle destRect = this.a(A_2, size.Width, size.Height);
			A_1.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
			imageAttributes.Dispose();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003954 File Offset: 0x00001B54
		private Rectangle a(Rectangle A_1, int A_2, int A_3)
		{
			ContentAlignment contentAlignment = this.a;
			if (contentAlignment <= ContentAlignment.MiddleRight)
			{
				if (contentAlignment == ContentAlignment.MiddleLeft || contentAlignment == ContentAlignment.MiddleCenter || contentAlignment == ContentAlignment.MiddleRight)
				{
					A_1.Y = A_1.Top + (A_1.Height - A_3) / 2;
				}
			}
			else if (contentAlignment == ContentAlignment.BottomLeft || contentAlignment == ContentAlignment.BottomCenter || contentAlignment == ContentAlignment.BottomRight)
			{
				A_1.Y = A_1.Bottom - A_3 - 2;
			}
			ContentAlignment contentAlignment2 = this.a;
			if (contentAlignment2 <= ContentAlignment.MiddleCenter)
			{
				switch (contentAlignment2)
				{
				case ContentAlignment.TopCenter:
					break;
				case (ContentAlignment)3:
					goto IL_CE;
				case ContentAlignment.TopRight:
					goto IL_BC;
				default:
					if (contentAlignment2 != ContentAlignment.MiddleCenter)
					{
						goto IL_CE;
					}
					break;
				}
			}
			else
			{
				if (contentAlignment2 == ContentAlignment.MiddleRight)
				{
					goto IL_BC;
				}
				if (contentAlignment2 != ContentAlignment.BottomCenter)
				{
					if (contentAlignment2 != ContentAlignment.BottomRight)
					{
						goto IL_CE;
					}
					goto IL_BC;
				}
			}
			A_1.X += (A_1.Width - A_2) / 2;
			goto IL_CE;
			IL_BC:
			A_1.X = A_1.Right - A_2 - 2;
			IL_CE:
			A_1.Width = A_2;
			A_1.Height = A_3;
			return A_1;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003A40 File Offset: 0x00001C40
		private void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null && (this.b != Color.Empty || this.a == WashMode.System || this.a != Color.Empty))
			{
				this.a = new Bitmap(this.a);
				if (this.b != Color.Empty)
				{
					this.a.MakeTransparent(this.b);
				}
				else
				{
					this.a.MakeTransparent(Color.Transparent);
				}
				Color color = this.a;
				if (this.a == WashMode.System)
				{
					if (this.a.ControlStyle.a().i().b)
					{
						color = this.a.a.a().i().a().a(GridColors.SelectedCardCaption);
					}
					else
					{
						color = SystemColors.ControlDark;
					}
				}
				if (color != Color.Empty)
				{
					this.a(this.a, color, 127);
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003B58 File Offset: 0x00001D58
		private unsafe Color a(BitmapData A_1, int A_2, int A_3)
		{
			if (A_1.PixelFormat == PixelFormat.Format32bppArgb)
			{
				byte* ptr = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_3 * (IntPtr)A_1.Stride) + (IntPtr)A_2 * 4;
				return Color.FromArgb((int)ptr[3], (int)ptr[2], (int)ptr[1], (int)(*ptr));
			}
			if (A_1.PixelFormat == PixelFormat.Format24bppRgb)
			{
				byte* ptr2 = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_3 * (IntPtr)A_1.Stride) + (IntPtr)A_2 * 3;
				return Color.FromArgb((int)ptr2[2], (int)ptr2[1], (int)(*ptr2));
			}
			return Color.Empty;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003BE4 File Offset: 0x00001DE4
		private unsafe void a(BitmapData A_1, Color A_2, int A_3, int A_4)
		{
			if (A_1.PixelFormat == PixelFormat.Format32bppArgb)
			{
				byte* ptr = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_4 * (IntPtr)A_1.Stride) + (IntPtr)A_3 * 4;
				*ptr = A_2.B;
				ptr[1] = A_2.G;
				ptr[2] = A_2.R;
				ptr[3] = A_2.A;
				return;
			}
			if (A_1.PixelFormat == PixelFormat.Format24bppRgb)
			{
				byte* ptr2 = (byte*)((byte*)((void*)A_1.Scan0) + (IntPtr)A_4 * (IntPtr)A_1.Stride) + (IntPtr)A_3 * 3;
				*ptr2 = A_2.B;
				ptr2[1] = A_2.G;
				ptr2[2] = A_2.R;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003C94 File Offset: 0x00001E94
		private void a(Bitmap A_1, Color A_2, int A_3)
		{
			if (A_1.PixelFormat != PixelFormat.Format24bppRgb && A_1.PixelFormat != PixelFormat.Format32bppArgb)
			{
				this.b(A_1, A_2, A_3);
				return;
			}
			BitmapData bitmapData = null;
			try
			{
				int height = A_1.Height;
				int width = A_1.Width;
				bitmapData = A_1.LockBits(new Rectangle(0, 0, A_1.Width, A_1.Height), ImageLockMode.ReadWrite, A_1.PixelFormat);
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						Color color = this.a(bitmapData, j, i);
						if (color.A != 0)
						{
							int num = (int)Math.Pow((double)(color.R * color.G * color.B), 0.3333333333333333);
							Color color2;
							if (num > A_3)
							{
								float a_ = (float)(num - A_3) / (float)(255 - A_3);
								color2 = this.a((int)color.A, Color.White, A_2, a_);
							}
							else
							{
								float a_2 = (float)num / (float)A_3;
								color2 = this.a((int)color.A, A_2, Color.Black, a_2);
							}
							if (!color.Equals(color2))
							{
								this.a(bitmapData, color2, j, i);
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				if (bitmapData != null)
				{
					try
					{
						A_1.UnlockBits(bitmapData);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003E38 File Offset: 0x00002038
		private void b(Bitmap A_1, Color A_2, int A_3)
		{
			int height = A_1.Height;
			int width = A_1.Width;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					Color pixel = A_1.GetPixel(j, i);
					if (pixel.A != 0)
					{
						int num = (int)Math.Pow((double)(pixel.R * pixel.G * pixel.B), 0.3333333333333333);
						Color color;
						if (num > A_3)
						{
							float a_ = (float)(num - A_3) / (float)(255 - A_3);
							color = this.a((int)pixel.A, Color.White, A_2, a_);
						}
						else
						{
							float a_2 = (float)num / (float)A_3;
							color = this.a((int)pixel.A, A_2, Color.Black, a_2);
						}
						A_1.SetPixel(j, i, color);
					}
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003F10 File Offset: 0x00002110
		private Color a(int A_1, Color A_2, Color A_3, float A_4)
		{
			int red = (int)((float)A_2.R * A_4 + (float)A_3.R * (1f - A_4));
			int green = (int)((float)A_2.G * A_4 + (float)A_3.G * (1f - A_4));
			int blue = (int)((float)A_2.B * A_4 + (float)A_3.B * (1f - A_4));
			return Color.FromArgb(A_1, red, green, blue);
		}

		// Token: 0x0400001C RID: 28
		internal GridEX a;

		// Token: 0x0400001D RID: 29
		private Image a;

		// Token: 0x0400001E RID: 30
		private Size a = Size.Empty;

		// Token: 0x0400001F RID: 31
		private ContentAlignment a = ContentAlignment.BottomRight;

		// Token: 0x04000020 RID: 32
		private WashMode a;

		// Token: 0x04000021 RID: 33
		private int a = 76;

		// Token: 0x04000022 RID: 34
		private Color a = Color.Empty;

		// Token: 0x04000023 RID: 35
		private Color b = Color.Empty;

		// Token: 0x04000024 RID: 36
		private Bitmap a;
	}
}
