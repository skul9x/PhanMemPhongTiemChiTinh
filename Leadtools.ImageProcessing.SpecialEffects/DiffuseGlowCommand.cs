using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200021F RID: 543
	public class DiffuseGlowCommand : RasterCommand
	{
		// Token: 0x06000432 RID: 1074 RVA: 0x000070B4 File Offset: 0x000064B4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor glowColor = this.GlowColor;
				RasterColor glowColor2 = this.GlowColor;
				RasterColor glowColor3 = this.GlowColor;
				uint num = (uint)((uint)glowColor2.G << 8);
				uint num2 = (uint)((int)glowColor3.B << 16 | (int)num);
				uint num3 = (uint)glowColor.R | num2;
				result = <Module>.L_DiffuseGlowBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this._glowAmount, (uint)this._clearAmount, (uint)this._spreadAmount, (uint)this._whiteNoiseRange, num3, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00006F9C File Offset: 0x0000639C
		public DiffuseGlowCommand(int glowAmount, int clearAmount, int spreadAmount, int whiteNoiseRange, RasterColor glowColor)
		{
			this._glowAmount = glowAmount;
			this._clearAmount = clearAmount;
			this._spreadAmount = spreadAmount;
			this._whiteNoiseRange = whiteNoiseRange;
			this._glowColor = glowColor;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00006F58 File Offset: 0x00006358
		public DiffuseGlowCommand()
		{
			this._glowAmount = 50;
			this._clearAmount = 100;
			this._spreadAmount = 30;
			this._whiteNoiseRange = 10;
			RasterColor glowColor = new RasterColor(0, 0, 0);
			this._glowColor = glowColor;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00006FD4 File Offset: 0x000063D4
		public override string ToString()
		{
			return "DiffuseGlow";
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00006FE8 File Offset: 0x000063E8
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00006FFC File Offset: 0x000063FC
		public int GlowAmount
		{
			get
			{
				return this._glowAmount;
			}
			set
			{
				this._glowAmount = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00007010 File Offset: 0x00006410
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x00007024 File Offset: 0x00006424
		public int ClearAmount
		{
			get
			{
				return this._clearAmount;
			}
			set
			{
				this._clearAmount = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00007038 File Offset: 0x00006438
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x0000704C File Offset: 0x0000644C
		public int SpreadAmount
		{
			get
			{
				return this._spreadAmount;
			}
			set
			{
				this._spreadAmount = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00007060 File Offset: 0x00006460
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00007074 File Offset: 0x00006474
		public int WhiteNoiseRange
		{
			get
			{
				return this._whiteNoiseRange;
			}
			set
			{
				this._whiteNoiseRange = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00007088 File Offset: 0x00006488
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x000070A0 File Offset: 0x000064A0
		public RasterColor GlowColor
		{
			get
			{
				return this._glowColor;
			}
			set
			{
				this._glowColor = value;
			}
		}

		// Token: 0x04000573 RID: 1395
		private int _glowAmount;

		// Token: 0x04000574 RID: 1396
		private int _clearAmount;

		// Token: 0x04000575 RID: 1397
		private int _spreadAmount;

		// Token: 0x04000576 RID: 1398
		private int _whiteNoiseRange;

		// Token: 0x04000577 RID: 1399
		private RasterColor _glowColor;
	}
}
