using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000234 RID: 564
	public class ColorThresholdCommandComponent
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x00007B9C File Offset: 0x00006F9C
		internal unsafe ColorThresholdCommandComponent(IntPtr value)
		{
			IntPtr intPtr = value;
			_COMPDATA* ptr = (_COMPDATA*)intPtr.ToPointer();
			this._flags = (ColorThresholdCommandFlags)(*(int*)(ptr + 12L / (long)sizeof(_COMPDATA)));
			this._minimumRange = *(int*)(ptr + 4L / (long)sizeof(_COMPDATA));
			this._maximumRange = *(int*)(ptr + 8L / (long)sizeof(_COMPDATA));
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00007B74 File Offset: 0x00006F74
		public ColorThresholdCommandComponent(int minimumRange, int maximumRange, ColorThresholdCommandFlags flags)
		{
			this._maximumRange = maximumRange;
			this._minimumRange = minimumRange;
			this._flags = flags;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00007B4C File Offset: 0x00006F4C
		public ColorThresholdCommandComponent()
		{
			this._maximumRange = 0;
			this._minimumRange = 0;
			this._flags = ColorThresholdCommandFlags.SetToMinimum;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00007BE4 File Offset: 0x00006FE4
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_COMPDATA* ptr = (_COMPDATA*)value.ToPointer();
			this._flags = (ColorThresholdCommandFlags)(*(int*)(ptr + 12L / (long)sizeof(_COMPDATA)));
			this._minimumRange = *(int*)(ptr + 4L / (long)sizeof(_COMPDATA));
			this._maximumRange = *(int*)(ptr + 8L / (long)sizeof(_COMPDATA));
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00007C24 File Offset: 0x00007024
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_COMPDATA* ptr = (_COMPDATA*)value.ToPointer();
			*(int*)ptr = 16;
			*(int*)(ptr + 4L / (long)sizeof(_COMPDATA)) = this._minimumRange;
			*(int*)(ptr + 8L / (long)sizeof(_COMPDATA)) = this._maximumRange;
			*(int*)(ptr + 12L / (long)sizeof(_COMPDATA)) = (int)this._flags;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00007CA8 File Offset: 0x000070A8
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00007C6C File Offset: 0x0000706C
		public int MinimumRange
		{
			get
			{
				return this._minimumRange;
			}
			set
			{
				this._minimumRange = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00007CBC File Offset: 0x000070BC
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00007C80 File Offset: 0x00007080
		public int MaximumRange
		{
			get
			{
				return this._maximumRange;
			}
			set
			{
				this._maximumRange = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00007CD0 File Offset: 0x000070D0
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00007C94 File Offset: 0x00007094
		public ColorThresholdCommandFlags Flags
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

		// Token: 0x0400056C RID: 1388
		private int _minimumRange;

		// Token: 0x0400056D RID: 1389
		private int _maximumRange;

		// Token: 0x0400056E RID: 1390
		private ColorThresholdCommandFlags _flags;
	}
}
