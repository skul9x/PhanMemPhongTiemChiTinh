using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000C5 RID: 197
	public class TimeLineWatermarkImage : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x000485EF File Offset: 0x000467EF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x000485F2 File Offset: 0x000467F2
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x000485F5 File Offset: 0x000467F5
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000485F8 File Offset: 0x000467F8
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

		// Token: 0x06000C0D RID: 3085 RVA: 0x00048744 File Offset: 0x00046944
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

		// Token: 0x06000C0E RID: 3086 RVA: 0x00048848 File Offset: 0x00046A48
		internal TimeLineWatermarkImage(TimeLine tmLine)
		{
			this.a = tmLine;
			this.a.SystemColorsChanged += this.a;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x000488AD File Offset: 0x00046AAD
		internal TimeLine a()
		{
			return this.a;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000488B8 File Offset: 0x00046AB8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.a != 76 || this.a != null || this.a != ContentAlignment.BottomRight || this.b != Color.Empty || this.a != Size.Empty || this.a != Color.Empty || this.a != WashMode.System;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00048934 File Offset: 0x00046B34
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

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x00048989 File Offset: 0x00046B89
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x00048991 File Offset: 0x00046B91
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("Represents the System.Drawing.Image object to use as watermark.")]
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x000489AF File Offset: 0x00046BAF
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x000489B7 File Offset: 0x00046BB7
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

		// Token: 0x06000C16 RID: 3094 RVA: 0x000489D4 File Offset: 0x00046BD4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x000489F4 File Offset: 0x00046BF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSize()
		{
			this.Size = Size.Empty;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x00048A01 File Offset: 0x00046C01
		// (set) Token: 0x06000C19 RID: 3097 RVA: 0x00048A09 File Offset: 0x00046C09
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
					this.a();
				}
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00048A21 File Offset: 0x00046C21
		// (set) Token: 0x06000C1B RID: 3099 RVA: 0x00048A29 File Offset: 0x00046C29
		[Description("Determines which color to use to wash the image")]
		[DefaultValue(WashMode.System)]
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

		// Token: 0x06000C1C RID: 3100 RVA: 0x00048A64 File Offset: 0x00046C64
		private void a(object A_1, EventArgs A_2)
		{
			this.b();
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00048A6C File Offset: 0x00046C6C
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x00048A74 File Offset: 0x00046C74
		[DefaultValue(76)]
		[Description("Indicates the alpha component that is applied when drawing the image.")]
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

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x00048A9E File Offset: 0x00046C9E
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x00048AA6 File Offset: 0x00046CA6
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

		// Token: 0x06000C21 RID: 3105 RVA: 0x00048AC9 File Offset: 0x00046CC9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWashColor()
		{
			return !this.a.Equals(Color.Empty);
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00048AE9 File Offset: 0x00046CE9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWashColor()
		{
			this.WashColor = Color.Empty;
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x00048AF6 File Offset: 0x00046CF6
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x00048AFE File Offset: 0x00046CFE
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

		// Token: 0x06000C25 RID: 3109 RVA: 0x00048B21 File Offset: 0x00046D21
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaskColor()
		{
			return !this.b.Equals(Color.Empty);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00048B41 File Offset: 0x00046D41
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaskColor()
		{
			this.MaskColor = Color.Empty;
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00048B4E File Offset: 0x00046D4E
		private void a()
		{
			if (this.a() != null)
			{
				this.a().Invalidate(true);
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00048B64 File Offset: 0x00046D64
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

		// Token: 0x06000C29 RID: 3113 RVA: 0x00048CA4 File Offset: 0x00046EA4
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

		// Token: 0x06000C2A RID: 3114 RVA: 0x00048D90 File Offset: 0x00046F90
		private void b()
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
				Color color = this.a;
				if (this.a == WashMode.System)
				{
					if (this.a.VisualStyle == VisualStyle.Office2007 || (this.a.ThemedAreas != ThemedArea.None && JNSX.a(this.a.j())))
					{
						JNSY jnsy = new JNSY(this.a.VisualStyle, this.a.Office2007ColorScheme, this.a.Office2007CustomColor);
						color = jnsy.c;
						jnsy.b();
					}
					else if (this.a.k() != null)
					{
						color = this.a.k().ControlDarkColor;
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

		// Token: 0x06000C2B RID: 3115 RVA: 0x00048EE0 File Offset: 0x000470E0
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

		// Token: 0x06000C2C RID: 3116 RVA: 0x00048F6C File Offset: 0x0004716C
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

		// Token: 0x06000C2D RID: 3117 RVA: 0x0004901C File Offset: 0x0004721C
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

		// Token: 0x06000C2E RID: 3118 RVA: 0x000491C0 File Offset: 0x000473C0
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

		// Token: 0x06000C2F RID: 3119 RVA: 0x00049298 File Offset: 0x00047498
		private Color a(int A_1, Color A_2, Color A_3, float A_4)
		{
			int red = (int)((float)A_2.R * A_4 + (float)A_3.R * (1f - A_4));
			int green = (int)((float)A_2.G * A_4 + (float)A_3.G * (1f - A_4));
			int blue = (int)((float)A_2.B * A_4 + (float)A_3.B * (1f - A_4));
			return Color.FromArgb(A_1, red, green, blue);
		}

		// Token: 0x040005A6 RID: 1446
		private TimeLine a;

		// Token: 0x040005A7 RID: 1447
		private Image a;

		// Token: 0x040005A8 RID: 1448
		private Size a = Size.Empty;

		// Token: 0x040005A9 RID: 1449
		private ContentAlignment a = ContentAlignment.BottomRight;

		// Token: 0x040005AA RID: 1450
		private WashMode a;

		// Token: 0x040005AB RID: 1451
		private int a = 76;

		// Token: 0x040005AC RID: 1452
		private Color a = Color.Empty;

		// Token: 0x040005AD RID: 1453
		private Color b = Color.Empty;

		// Token: 0x040005AE RID: 1454
		private Bitmap a;
	}
}
