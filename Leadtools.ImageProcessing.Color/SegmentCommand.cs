using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200025B RID: 603
	public class SegmentCommand : RasterCommand
	{
		// Token: 0x06000544 RID: 1348 RVA: 0x0000A448 File Offset: 0x00009848
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_SegmentBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Threshold, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0000A3C0 File Offset: 0x000097C0
		public SegmentCommand(int threshold, SegmentCommandFlags flags)
		{
			this._threshold = threshold;
			this._flags = flags;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0000A39C File Offset: 0x0000979C
		public SegmentCommand()
		{
			this._threshold = 0;
			this._flags = SegmentCommandFlags.None;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0000A3E4 File Offset: 0x000097E4
		public override string ToString()
		{
			return "Segment";
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000A3F8 File Offset: 0x000097F8
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0000A420 File Offset: 0x00009820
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0000A40C File Offset: 0x0000980C
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x0000A434 File Offset: 0x00009834
		public SegmentCommandFlags Flags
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

		// Token: 0x040005F6 RID: 1526
		private int _threshold;

		// Token: 0x040005F7 RID: 1527
		private SegmentCommandFlags _flags;
	}
}
