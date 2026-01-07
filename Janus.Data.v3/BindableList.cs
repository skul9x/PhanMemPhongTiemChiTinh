using System;
using System.Collections;
using System.ComponentModel;

namespace Janus.Data
{
	// Token: 0x02000010 RID: 16
	public class BindableList
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00004E73 File Offset: 0x00003E73
		public BindableList(IList list)
		{
			this.a = list;
			this.a = (list as IBindingList);
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00004E8E File Offset: 0x00003E8E
		public IList List
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00004E96 File Offset: 0x00003E96
		public IBindingList BindingList
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00004E9E File Offset: 0x00003E9E
		internal bool a()
		{
			return this.a == null || this.a.AllowRemove;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00004EB5 File Offset: 0x00003EB5
		public virtual object AddNew()
		{
			if (this.a != null)
			{
				return this.a.AddNew();
			}
			return null;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00004ECC File Offset: 0x00003ECC
		public virtual bool SupportsChangeNotification
		{
			get
			{
				return this.a != null && this.a.SupportsChangeNotification;
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600010D RID: 269 RVA: 0x00004EE3 File Offset: 0x00003EE3
		// (remove) Token: 0x0600010E RID: 270 RVA: 0x00004EF9 File Offset: 0x00003EF9
		public virtual event ListChangedEventHandler ListChanged
		{
			add
			{
				if (this.a != null)
				{
					this.a.ListChanged += value;
				}
			}
			remove
			{
				if (this.a != null)
				{
					this.a.ListChanged -= value;
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00004F0F File Offset: 0x00003F0F
		public int Count
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Count;
				}
				return 0;
			}
		}

		// Token: 0x17000044 RID: 68
		public object this[int index]
		{
			get
			{
				if (this.a != null)
				{
					return this.a[index];
				}
				return null;
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00004F40 File Offset: 0x00003F40
		public void CancelAddNew(int index)
		{
			ICancelAddNew cancelAddNew = this.a as ICancelAddNew;
			if (cancelAddNew != null)
			{
				cancelAddNew.CancelNew(index);
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004F64 File Offset: 0x00003F64
		public void EndAddNew(object dataRow)
		{
			ICancelAddNew cancelAddNew = this.a as ICancelAddNew;
			if (cancelAddNew != null)
			{
				int itemIndex = this.a.IndexOf(dataRow);
				cancelAddNew.EndNew(itemIndex);
			}
		}

		// Token: 0x0400003A RID: 58
		private IBindingList a;

		// Token: 0x0400003B RID: 59
		private IList a;
	}
}
