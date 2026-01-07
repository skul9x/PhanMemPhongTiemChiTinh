using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000012 RID: 18
	[CLSCompliant(true)]
	[XmlRoot]
	public class FindGroupContext : ReportPageRequestContext
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00005212 File Offset: 0x00004212
		public FindGroupContext()
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005229 File Offset: 0x00004229
		public FindGroupContext(int[] arrGroupPath, ReportPageRequestContext requestContext) : base(requestContext)
		{
			this.groupPath = arrGroupPath;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005248 File Offset: 0x00004248
		public FindGroupContext(FindGroupContext requestContext) : base(requestContext)
		{
			if (requestContext.groupPath != null)
			{
				this.groupPath = (int[])requestContext.groupPath.Clone();
			}
			else
			{
				this.groupPath = null;
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000529C File Offset: 0x0000429C
		public override object Clone()
		{
			return new FindGroupContext(this);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000052B4 File Offset: 0x000042B4
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000052CC File Offset: 0x000042CC
		[XmlArrayItem(typeof(int))]
		[XmlArray]
		public int[] GroupPath
		{
			get
			{
				return this.groupPath;
			}
			set
			{
				this.groupPath = value;
			}
		}

		// Token: 0x04000050 RID: 80
		private int[] groupPath = new int[0];
	}
}
