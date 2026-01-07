using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200021D RID: 541
	public class DiceEffectCommand : RasterCommand
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x00006EC4 File Offset: 0x000062C4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterColor borderColor = this.BorderColor;
			RasterColor borderColor2 = this.BorderColor;
			RasterColor borderColor3 = this.BorderColor;
			uint num = (uint)((uint)borderColor2.G << 8);
			uint num2 = (uint)((int)borderColor3.B << 16 | (int)num);
			uint num3 = (uint)borderColor.R | num2;
			int result;
			try
			{
				result = <Module>.L_DiceEffectBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.XBlock, (uint)this.YBlock, (uint)this.Randomize, (uint)this.Flags, num3);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00006DAC File Offset: 0x000061AC
		public DiceEffectCommand(int xblock, int yblock, int randomize, DiceEffectCommandFlags flags, RasterColor borderColor)
		{
			this._xblock = xblock;
			this._yblock = yblock;
			this._randomize = randomize;
			this._flags = flags;
			this._borderColor = borderColor;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00006D6C File Offset: 0x0000616C
		public DiceEffectCommand()
		{
			this._xblock = 0;
			this._yblock = 0;
			this._randomize = 0;
			this._flags = DiceEffectCommandFlags.None;
			RasterColor borderColor = new RasterColor(0, 0, 0);
			this._borderColor = borderColor;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00006DE4 File Offset: 0x000061E4
		public override string ToString()
		{
			return "Dice Effect";
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00006DF8 File Offset: 0x000061F8
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00006E60 File Offset: 0x00006260
		public int XBlock
		{
			get
			{
				return this._xblock;
			}
			set
			{
				this._xblock = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00006E0C File Offset: 0x0000620C
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00006E74 File Offset: 0x00006274
		public int YBlock
		{
			get
			{
				return this._yblock;
			}
			set
			{
				this._yblock = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00006E20 File Offset: 0x00006220
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00006E88 File Offset: 0x00006288
		public int Randomize
		{
			get
			{
				return this._randomize;
			}
			set
			{
				this._randomize = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00006E34 File Offset: 0x00006234
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00006E9C File Offset: 0x0000629C
		public RasterColor BorderColor
		{
			get
			{
				return this._borderColor;
			}
			set
			{
				this._borderColor = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00006E4C File Offset: 0x0000624C
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00006EB0 File Offset: 0x000062B0
		public DiceEffectCommandFlags Flags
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

		// Token: 0x04000568 RID: 1384
		private int _xblock;

		// Token: 0x04000569 RID: 1385
		private int _yblock;

		// Token: 0x0400056A RID: 1386
		private int _randomize;

		// Token: 0x0400056B RID: 1387
		private DiceEffectCommandFlags _flags;

		// Token: 0x0400056C RID: 1388
		private RasterColor _borderColor;
	}
}
