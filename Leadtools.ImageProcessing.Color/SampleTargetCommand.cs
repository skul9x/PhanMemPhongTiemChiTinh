using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000259 RID: 601
	public class SampleTargetCommand : RasterCommand
	{
		// Token: 0x0600053A RID: 1338 RVA: 0x0000A2D8 File Offset: 0x000096D8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor sampleColor = this.SampleColor;
				RasterColor sampleColor2 = this.SampleColor;
				RasterColor sampleColor3 = this.SampleColor;
				uint num = (uint)((uint)sampleColor2.G << 8);
				uint num2 = (uint)((int)sampleColor3.B << 16 | (int)num);
				uint num3 = (uint)sampleColor.R | num2;
				RasterColor targetColor = this.TargetColor;
				RasterColor targetColor2 = this.TargetColor;
				RasterColor targetColor3 = this.TargetColor;
				uint num4 = (uint)((uint)targetColor2.G << 8);
				uint num5 = (uint)((int)targetColor3.B << 16 | (int)num4);
				uint num6 = (uint)targetColor.R | num5;
				result = <Module>.L_SampleTargetBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), num3, num6, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0000A21C File Offset: 0x0000961C
		public SampleTargetCommand(RasterColor sampleColor, RasterColor targetColor, SampleTargetCommandFlags flags)
		{
			this._flags = flags;
			this._sampleColor = sampleColor;
			this._targetColor = targetColor;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0000A1DC File Offset: 0x000095DC
		public SampleTargetCommand()
		{
			this._flags = (SampleTargetCommandFlags.Rgb | SampleTargetCommandFlags.Low);
			RasterColor sampleColor = new RasterColor(0, 0, 0);
			this._sampleColor = sampleColor;
			RasterColor targetColor = new RasterColor(0, 0, 0);
			this._targetColor = targetColor;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0000A244 File Offset: 0x00009644
		public override string ToString()
		{
			return "Sample Target";
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000A284 File Offset: 0x00009684
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x0000A29C File Offset: 0x0000969C
		public RasterColor TargetColor
		{
			get
			{
				return this._targetColor;
			}
			set
			{
				this._targetColor = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0000A258 File Offset: 0x00009658
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x0000A270 File Offset: 0x00009670
		public RasterColor SampleColor
		{
			get
			{
				return this._sampleColor;
			}
			set
			{
				this._sampleColor = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0000A2B0 File Offset: 0x000096B0
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0000A2C4 File Offset: 0x000096C4
		public SampleTargetCommandFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x040005EA RID: 1514
		private SampleTargetCommandFlags _flags;

		// Token: 0x040005EB RID: 1515
		private RasterColor _sampleColor;

		// Token: 0x040005EC RID: 1516
		private RasterColor _targetColor;
	}
}
