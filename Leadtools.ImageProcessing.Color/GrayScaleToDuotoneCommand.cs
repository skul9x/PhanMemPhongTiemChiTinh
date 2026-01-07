using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000241 RID: 577
	public class GrayScaleToDuotoneCommand : RasterCommand
	{
		// Token: 0x060004A4 RID: 1188 RVA: 0x0000872C File Offset: 0x00007B2C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagRGBQUAD* ptr = (tagRGBQUAD*)RasterColor.Convert(this.NewColor).ToPointer();
				RasterColor color = this.Color;
				RasterColor color2 = this.Color;
				RasterColor color3 = this.Color;
				uint num = (uint)((uint)color2.G << 8);
				uint num2 = (uint)((int)color3.B << 16 | (int)num);
				uint num3 = (uint)color.R | num2;
				result = <Module>.L_GrayScaleToDuotone((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, num3, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00008674 File Offset: 0x00007A74
		public GrayScaleToDuotoneCommand(RasterColor[] newColor, RasterColor color, GrayScaleToDuotoneCommandMixingType type)
		{
			this._newColor = newColor;
			this._color = color;
			this._type = type;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00008628 File Offset: 0x00007A28
		public GrayScaleToDuotoneCommand()
		{
			this._newColor = null;
			this._color.R = byte.MaxValue;
			this._color.G = 0;
			this._color.B = 0;
			this._type = GrayScaleToDuotoneCommandMixingType.MixWithOldValue;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000869C File Offset: 0x00007A9C
		public override string ToString()
		{
			return "Grayscale To Duotone";
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x000086C8 File Offset: 0x00007AC8
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00008704 File Offset: 0x00007B04
		public RasterColor[] NewColor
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x000086B0 File Offset: 0x00007AB0
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x000086F0 File Offset: 0x00007AF0
		public RasterColor Color
		{
			get
			{
				return this._color;
			}
			set
			{
				this._color = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x000086DC File Offset: 0x00007ADC
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x00008718 File Offset: 0x00007B18
		public GrayScaleToDuotoneCommandMixingType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x04000596 RID: 1430
		private RasterColor[] _newColor;

		// Token: 0x04000597 RID: 1431
		private RasterColor _color;

		// Token: 0x04000598 RID: 1432
		private GrayScaleToDuotoneCommandMixingType _type;
	}
}
