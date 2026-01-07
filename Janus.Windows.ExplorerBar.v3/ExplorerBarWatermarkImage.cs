using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using Janus.Windows.Common.Layouts;
using Janus.Windows.ExplorerBar.Design;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000015 RID: 21
	public class ExplorerBarWatermarkImage : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00013253 File Offset: 0x00011453
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00013256 File Offset: 0x00011456
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00013259 File Offset: 0x00011459
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0001325C File Offset: 0x0001145C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), 76);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓊᓜᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓊᓜᓑᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (WashMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓊᓜᓑᒶᓘᓍᓎ"), typeof(WashMode), WashMode.System);
			this.a = (ContentAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗ"), typeof(ContentAlignment), ContentAlignment.BottomRight);
			this.b();
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000133A8 File Offset: 0x000115A8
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

		// Token: 0x060002BD RID: 701 RVA: 0x000134AC File Offset: 0x000116AC
		internal ExplorerBarWatermarkImage(ExplorerBar explorer)
		{
			this.a = explorer;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x000134FC File Offset: 0x000116FC
		internal ExplorerBarWatermarkImage(ExplorerBarGroup group)
		{
			this.a = group;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0001354C File Offset: 0x0001174C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.a != 76 || this.a != null || this.a != ContentAlignment.BottomRight || this.b != Color.Empty || this.a != Size.Empty || this.a != Color.Empty || this.a != WashMode.System;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000135C8 File Offset: 0x000117C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = 76;
			this.a = null;
			this.a = ContentAlignment.BottomRight;
			this.b = Color.Empty;
			this.a = Size.Empty;
			this.a = Color.Empty;
			this.a = WashMode.System;
			this.a();
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0001361D File Offset: 0x0001181D
		internal ExplorerBar a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return this.a.ExplorerBar;
			}
			return null;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00013643 File Offset: 0x00011843
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0001364B File Offset: 0x0001184B
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Description("Represents the System.Drawing.Image object to use as watermark.")]
		[DefaultValue(null)]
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
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00013669 File Offset: 0x00011869
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x00013671 File Offset: 0x00011871
		[Description("Indicates the size of the image. If empty, the size of the image will be used.")]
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
					this.a();
				}
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0001368E File Offset: 0x0001188E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000136AE File Offset: 0x000118AE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSize()
		{
			this.Size = Size.Empty;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x000136BB File Offset: 0x000118BB
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x000136C3 File Offset: 0x000118C3
		[Description("Indicates the alignment of the image on the control.")]
		[DefaultValue(ContentAlignment.BottomRight)]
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
					this.a();
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002CA RID: 714 RVA: 0x000136DB File Offset: 0x000118DB
		// (set) Token: 0x060002CB RID: 715 RVA: 0x000136E3 File Offset: 0x000118E3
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
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0001371E File Offset: 0x0001191E
		// (set) Token: 0x060002CD RID: 717 RVA: 0x00013726 File Offset: 0x00011926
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
					this.a();
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00013750 File Offset: 0x00011950
		// (set) Token: 0x060002CF RID: 719 RVA: 0x00013758 File Offset: 0x00011958
		[Description("The color to apply to the image when WashMode is UseWashColor")]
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
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0001377B File Offset: 0x0001197B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWashColor()
		{
			return !this.a.Equals(Color.Empty);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0001379B File Offset: 0x0001199B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWashColor()
		{
			this.WashColor = Color.Empty;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x000137A8 File Offset: 0x000119A8
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x000137B0 File Offset: 0x000119B0
		[Description("The color to treat as transparent.")]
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
					this.b();
					this.a();
				}
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000137D3 File Offset: 0x000119D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaskColor()
		{
			return !this.b.Equals(Color.Empty);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000137F3 File Offset: 0x000119F3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaskColor()
		{
			this.MaskColor = Color.Empty;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00013800 File Offset: 0x00011A00
		private void a()
		{
			if (this.a() != null)
			{
				this.a().Invalidate(true);
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00013818 File Offset: 0x00011A18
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

		// Token: 0x060002D8 RID: 728 RVA: 0x00013958 File Offset: 0x00011B58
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

		// Token: 0x060002D9 RID: 729 RVA: 0x00013A44 File Offset: 0x00011C44
		internal void b()
		{
			if (this.a == null || this.a.c())
			{
				return;
			}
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
				Color color = this.a;
				if (this.a == WashMode.System)
				{
					if (this.a() != null && this.a().ThemedAreas != ThemedArea.None && JNSD.a(false))
					{
						JNSD jnsd = new JNSD();
						color = jnsd.l;
						jnsd.a();
					}
					else if (this.a.i() != null)
					{
						color = this.a.i().ControlDarkColor;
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

		// Token: 0x060002DA RID: 730 RVA: 0x00013B74 File Offset: 0x00011D74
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

		// Token: 0x060002DB RID: 731 RVA: 0x00013C00 File Offset: 0x00011E00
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

		// Token: 0x060002DC RID: 732 RVA: 0x00013CB0 File Offset: 0x00011EB0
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

		// Token: 0x060002DD RID: 733 RVA: 0x00013E54 File Offset: 0x00012054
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

		// Token: 0x060002DE RID: 734 RVA: 0x00013F2C File Offset: 0x0001212C
		private Color a(int A_1, Color A_2, Color A_3, float A_4)
		{
			int red = (int)((float)A_2.R * A_4 + (float)A_3.R * (1f - A_4));
			int green = (int)((float)A_2.G * A_4 + (float)A_3.G * (1f - A_4));
			int blue = (int)((float)A_2.B * A_4 + (float)A_3.B * (1f - A_4));
			return Color.FromArgb(A_1, red, green, blue);
		}

		// Token: 0x04000115 RID: 277
		private ExplorerBarGroup a;

		// Token: 0x04000116 RID: 278
		private ExplorerBar a;

		// Token: 0x04000117 RID: 279
		private Image a;

		// Token: 0x04000118 RID: 280
		private Size a = Size.Empty;

		// Token: 0x04000119 RID: 281
		private ContentAlignment a = ContentAlignment.BottomRight;

		// Token: 0x0400011A RID: 282
		private WashMode a;

		// Token: 0x0400011B RID: 283
		private int a = 76;

		// Token: 0x0400011C RID: 284
		private Color a = Color.Empty;

		// Token: 0x0400011D RID: 285
		private Color b = Color.Empty;

		// Token: 0x0400011E RID: 286
		private Bitmap a;
	}
}
