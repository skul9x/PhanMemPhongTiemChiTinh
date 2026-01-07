using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000230 RID: 560
	public class GlowCommand : RasterCommand
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x0000867C File Offset: 0x00007A7C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_GlowFilterBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Dimension, (uint)this.Brightness, (uint)this.Threshold, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000085C8 File Offset: 0x000079C8
		public GlowCommand(int dimension, int brightness, int threshold)
		{
			this._dimension = dimension;
			this._brightness = brightness;
			this._threshold = threshold;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000085A0 File Offset: 0x000079A0
		public GlowCommand()
		{
			this._dimension = 3;
			this._brightness = 1;
			this._threshold = 0;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000085F0 File Offset: 0x000079F0
		public override string ToString()
		{
			return "Glow";
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00008604 File Offset: 0x00007A04
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x00008618 File Offset: 0x00007A18
		public int Dimension
		{
			get
			{
				return this._dimension;
			}
			set
			{
				this._dimension = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0000862C File Offset: 0x00007A2C
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x00008640 File Offset: 0x00007A40
		public int Brightness
		{
			get
			{
				return this._brightness;
			}
			set
			{
				this._brightness = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00008654 File Offset: 0x00007A54
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x00008668 File Offset: 0x00007A68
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

		// Token: 0x040005D9 RID: 1497
		private int _dimension;

		// Token: 0x040005DA RID: 1498
		private int _brightness;

		// Token: 0x040005DB RID: 1499
		private int _threshold;
	}
}
