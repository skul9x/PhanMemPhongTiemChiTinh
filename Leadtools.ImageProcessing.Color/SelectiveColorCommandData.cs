using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200025D RID: 605
	public class SelectiveColorCommandData
	{
		// Token: 0x0600054C RID: 1356 RVA: 0x0000A4F8 File Offset: 0x000098F8
		internal SelectiveColorCommandData(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000A4C8 File Offset: 0x000098C8
		public SelectiveColorCommandData(int cyan, int magenta, int yellow, int black)
		{
			this._cyan = cyan;
			this._magenta = magenta;
			this._yellow = yellow;
			this._black = black;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0000A498 File Offset: 0x00009898
		public SelectiveColorCommandData()
		{
			this._cyan = 0;
			this._magenta = 0;
			this._yellow = 0;
			this._black = 0;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000A514 File Offset: 0x00009914
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_SELCLRINF* ptr = (_SELCLRINF*)value.ToPointer();
			this._cyan = (int)(*(sbyte*)ptr);
			this._magenta = (int)(*(sbyte*)(ptr + 1L / (long)sizeof(_SELCLRINF)));
			this._yellow = (int)(*(sbyte*)(ptr + 2L / (long)sizeof(_SELCLRINF)));
			this._black = (int)(*(sbyte*)(ptr + 3L / (long)sizeof(_SELCLRINF)));
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0000A554 File Offset: 0x00009954
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_SELCLRINF* ptr = (_SELCLRINF*)value.ToPointer();
			*(byte*)ptr = (byte)this._cyan;
			*(byte*)(ptr + 1L / (long)sizeof(_SELCLRINF)) = (byte)this._magenta;
			*(byte*)(ptr + 2L / (long)sizeof(_SELCLRINF)) = (byte)this._yellow;
			*(byte*)(ptr + 3L / (long)sizeof(_SELCLRINF)) = (byte)this._black;
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0000A594 File Offset: 0x00009994
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x0000A5A8 File Offset: 0x000099A8
		public int Cyan
		{
			get
			{
				return this._cyan;
			}
			set
			{
				this._cyan = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0000A5BC File Offset: 0x000099BC
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x0000A5D0 File Offset: 0x000099D0
		public int Magenta
		{
			get
			{
				return this._magenta;
			}
			set
			{
				this._magenta = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0000A5E4 File Offset: 0x000099E4
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x0000A5F8 File Offset: 0x000099F8
		public int Yellow
		{
			get
			{
				return this._yellow;
			}
			set
			{
				this._yellow = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0000A60C File Offset: 0x00009A0C
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x0000A620 File Offset: 0x00009A20
		public int Black
		{
			get
			{
				return this._black;
			}
			set
			{
				this._black = value;
			}
		}

		// Token: 0x04000600 RID: 1536
		private int _cyan;

		// Token: 0x04000601 RID: 1537
		private int _magenta;

		// Token: 0x04000602 RID: 1538
		private int _yellow;

		// Token: 0x04000603 RID: 1539
		private int _black;
	}
}
