using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200022E RID: 558
	public class GlassEffectCommand : RasterCommand
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0000854C File Offset: 0x0000794C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_GlassEffectBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.CellWidth, (uint)this.CellHeight, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00008498 File Offset: 0x00007898
		public GlassEffectCommand(int cellWidth, int cellHeight, GlassEffectCommandFlags flags)
		{
			this._cellWidth = cellWidth;
			this._cellHeight = cellHeight;
			this._flags = flags;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0000846C File Offset: 0x0000786C
		public GlassEffectCommand()
		{
			this._cellWidth = 10;
			this._cellHeight = 10;
			this._flags = (GlassEffectCommandFlags.HeightFrequency | GlassEffectCommandFlags.WidthFrequency);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000084C0 File Offset: 0x000078C0
		public override string ToString()
		{
			return "Glass Effect";
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x000084D4 File Offset: 0x000078D4
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x000084E8 File Offset: 0x000078E8
		public int CellWidth
		{
			get
			{
				return this._cellWidth;
			}
			set
			{
				this._cellWidth = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x000084FC File Offset: 0x000078FC
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x00008510 File Offset: 0x00007910
		public int CellHeight
		{
			get
			{
				return this._cellHeight;
			}
			set
			{
				this._cellHeight = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00008524 File Offset: 0x00007924
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00008538 File Offset: 0x00007938
		public GlassEffectCommandFlags Flags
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

		// Token: 0x040005D0 RID: 1488
		private int _cellWidth;

		// Token: 0x040005D1 RID: 1489
		private int _cellHeight;

		// Token: 0x040005D2 RID: 1490
		private GlassEffectCommandFlags _flags;
	}
}
