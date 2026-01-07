using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000255 RID: 597
	public class RevEffectCommand : RasterCommand
	{
		// Token: 0x06000623 RID: 1571 RVA: 0x0000BDAC File Offset: 0x0000B1AC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_RevEffectBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.LineSpace, (uint)this.MaximumHeight, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0000BD24 File Offset: 0x0000B124
		public RevEffectCommand(int lineSpace, int maximumHeight)
		{
			this._lineSpace = lineSpace;
			this._maximumHeight = maximumHeight;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0000BD00 File Offset: 0x0000B100
		public RevEffectCommand()
		{
			this._lineSpace = 0;
			this._maximumHeight = 0;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0000BD48 File Offset: 0x0000B148
		public override string ToString()
		{
			return "Rev Effect";
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0000BD5C File Offset: 0x0000B15C
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0000BD84 File Offset: 0x0000B184
		public int LineSpace
		{
			get
			{
				return this._lineSpace;
			}
			set
			{
				this._lineSpace = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0000BD70 File Offset: 0x0000B170
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0000BD98 File Offset: 0x0000B198
		public int MaximumHeight
		{
			get
			{
				return this._maximumHeight;
			}
			set
			{
				this._maximumHeight = value;
			}
		}

		// Token: 0x040006B8 RID: 1720
		private int _lineSpace;

		// Token: 0x040006B9 RID: 1721
		private int _maximumHeight;
	}
}
