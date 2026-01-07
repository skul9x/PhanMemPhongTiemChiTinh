using System;
using System.Globalization;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class AstmField
	{
		// Token: 0x0600002B RID: 43 RVA: 0x000029C0 File Offset: 0x00000BC0
		public AstmField(int index) : this(index, string.Empty)
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000029D1 File Offset: 0x00000BD1
		public AstmField(int index, string data)
		{
			this.Data = data;
			this.Index = index;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000029EC File Offset: 0x00000BEC
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002A03 File Offset: 0x00000C03
		public string Data { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002A0C File Offset: 0x00000C0C
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002A23 File Offset: 0x00000C23
		public int Index { get; set; }

		// Token: 0x06000031 RID: 49 RVA: 0x00002A2C File Offset: 0x00000C2C
		public override string ToString()
		{
			return string.Format("{0}:\t{1}", this.Index.ToString(CultureInfo.InvariantCulture).PadRight(4), this.Data);
		}
	}
}
