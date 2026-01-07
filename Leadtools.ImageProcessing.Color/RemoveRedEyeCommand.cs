using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000258 RID: 600
	public class RemoveRedEyeCommand : RasterCommand
	{
		// Token: 0x06000530 RID: 1328 RVA: 0x0000A154 File Offset: 0x00009554
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor newColor = this.NewColor;
				RasterColor newColor2 = this.NewColor;
				RasterColor newColor3 = this.NewColor;
				uint num = (uint)((uint)newColor2.G << 8);
				uint num2 = (uint)((int)newColor3.B << 16 | (int)num);
				result = <Module>.L_RemoveRedeyeBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)newColor.R | num2, (uint)this.Threshold, this.Lightness, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0000A118 File Offset: 0x00009518
		public RemoveRedEyeCommand(RasterColor newColor, int threshold, int lightness)
		{
			this._newColor = newColor;
			this._threshold = threshold;
			this._lightness = lightness;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0000A0D0 File Offset: 0x000094D0
		public RemoveRedEyeCommand()
		{
			this._newColor.R = 0;
			this._newColor.G = 0;
			this._newColor.B = 0;
			this._threshold = 0;
			this._lightness = 0;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0000A068 File Offset: 0x00009468
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0000A054 File Offset: 0x00009454
		public RasterColor NewColor
		{
			get
			{
				return this._newColor;
			}
			set
			{
				this._newColor = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0000A094 File Offset: 0x00009494
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0000A080 File Offset: 0x00009480
		public int Threshold
		{
			get
			{
				return this._threshold;
			}
			set
			{
				this._threshold = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0000A0BC File Offset: 0x000094BC
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0000A0A8 File Offset: 0x000094A8
		public int Lightness
		{
			get
			{
				return this._lightness;
			}
			set
			{
				this._lightness = value;
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0000A140 File Offset: 0x00009540
		public override string ToString()
		{
			return "Remove Red Eye";
		}

		// Token: 0x040005E7 RID: 1511
		private RasterColor _newColor;

		// Token: 0x040005E8 RID: 1512
		private int _threshold;

		// Token: 0x040005E9 RID: 1513
		private int _lightness;
	}
}
