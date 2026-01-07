using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x0200003F RID: 63
	public class TimingResults
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00003BF0 File Offset: 0x00001DF0
		public double TotalTime
		{
			get
			{
				return this.totalTime;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00003C08 File Offset: 0x00001E08
		public IDictionary<string, double> Prepare
		{
			get
			{
				return this.prepare;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00003C20 File Offset: 0x00001E20
		public IDictionary<string, double> Process
		{
			get
			{
				return this.process;
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00003C38 File Offset: 0x00001E38
		public TimingResults(double totalTime, IDictionary<string, double> prepare, IDictionary<string, double> process)
		{
			this.totalTime = totalTime;
			this.prepare = prepare;
			this.process = process;
		}

		// Token: 0x04000080 RID: 128
		private readonly double totalTime;

		// Token: 0x04000081 RID: 129
		private readonly IDictionary<string, double> prepare;

		// Token: 0x04000082 RID: 130
		private readonly IDictionary<string, double> process;
	}
}
