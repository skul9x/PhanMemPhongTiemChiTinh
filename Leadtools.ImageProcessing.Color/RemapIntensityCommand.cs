using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000256 RID: 598
	public class RemapIntensityCommand : RasterCommand
	{
		// Token: 0x06000528 RID: 1320 RVA: 0x00009FE8 File Offset: 0x000093E8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int[] lookupTable = this._lookupTable;
			int num;
			if (lookupTable != null)
			{
				num = lookupTable.Length;
			}
			else
			{
				num = 0;
			}
			ref int int32& = (lookupTable == null) ? 0L : ref lookupTable[0];
			int result;
			try
			{
				result = <Module>.L_RemapBitmapIntensity((_BITMAPHANDLE*)bitmap.ToPointer(), ref int32&, (uint)num, (uint)this._flags);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
			}
			return result;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00009F60 File Offset: 0x00009360
		public RemapIntensityCommand(RemapIntensityCommandFlags flags, int[] lookupTable)
		{
			this._flags = flags;
			this._lookupTable = lookupTable;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00009F3C File Offset: 0x0000933C
		public RemapIntensityCommand()
		{
			this._flags = RemapIntensityCommandFlags.Master;
			this._lookupTable = null;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00009F84 File Offset: 0x00009384
		public override string ToString()
		{
			return "Remap Intensity";
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00009F98 File Offset: 0x00009398
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x00009FAC File Offset: 0x000093AC
		public RemapIntensityCommandFlags Flags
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

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00009FC0 File Offset: 0x000093C0
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x00009FD4 File Offset: 0x000093D4
		public int[] LookupTable
		{
			get
			{
				return this._lookupTable;
			}
			set
			{
				this._lookupTable = value;
			}
		}

		// Token: 0x040005DE RID: 1502
		private RemapIntensityCommandFlags _flags;

		// Token: 0x040005DF RID: 1503
		private int[] _lookupTable;
	}
}
