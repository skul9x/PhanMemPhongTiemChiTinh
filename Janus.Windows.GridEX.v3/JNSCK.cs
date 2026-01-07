using System;
using System.Drawing;
using Janus.Data;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000184 RID: 388
	internal class JNSCK : IJanusValueItem
	{
		// Token: 0x06001B3C RID: 6972 RVA: 0x000A1FEB File Offset: 0x000A01EB
		internal JNSCK(object dataRow)
		{
			this.a = dataRow;
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001B3D RID: 6973 RVA: 0x000A1FFA File Offset: 0x000A01FA
		// (set) Token: 0x06001B3E RID: 6974 RVA: 0x000A2002 File Offset: 0x000A0202
		Image IJanusValueItem.Image
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x000A200B File Offset: 0x000A020B
		// (set) Token: 0x06001B40 RID: 6976 RVA: 0x000A2013 File Offset: 0x000A0213
		int IJanusValueItem.ImageIndex
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x000A201C File Offset: 0x000A021C
		object IJanusValueItem.DataRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001B42 RID: 6978 RVA: 0x000A2024 File Offset: 0x000A0224
		// (set) Token: 0x06001B43 RID: 6979 RVA: 0x000A202C File Offset: 0x000A022C
		object IJanusValueItem.Value
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001B44 RID: 6980 RVA: 0x000A2035 File Offset: 0x000A0235
		// (set) Token: 0x06001B45 RID: 6981 RVA: 0x000A203D File Offset: 0x000A023D
		string IJanusValueItem.Text
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000B4A RID: 2890
		private Image a;

		// Token: 0x04000B4B RID: 2891
		private int a;

		// Token: 0x04000B4C RID: 2892
		private string a;

		// Token: 0x04000B4D RID: 2893
		private object a;

		// Token: 0x04000B4E RID: 2894
		private object b;
	}
}
