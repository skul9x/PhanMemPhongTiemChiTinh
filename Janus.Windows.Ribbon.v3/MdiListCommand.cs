using System;
using System.ComponentModel;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200004E RID: 78
	public class MdiListCommand : DropDownCommand
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x0003B59D File Offset: 0x0003979D
		public MdiListCommand()
		{
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0003B5A5 File Offset: 0x000397A5
		public MdiListCommand(string key) : base(key)
		{
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0003B5AE File Offset: 0x000397AE
		public MdiListCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0003B5B9 File Offset: 0x000397B9
		public MdiListCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0003B5D7 File Offset: 0x000397D7
		internal override CommandType CommandType
		{
			get
			{
				return base.CommandType;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0003B5DF File Offset: 0x000397DF
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0003B5E7 File Offset: 0x000397E7
		[DefaultValue(false)]
		public bool ShowFormIcon
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x04000509 RID: 1289
		private new bool a;
	}
}
