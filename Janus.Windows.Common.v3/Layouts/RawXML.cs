using System;
using System.Runtime.InteropServices;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x02000029 RID: 41
	[ComVisible(false)]
	public struct RawXML
	{
		// Token: 0x0600024D RID: 589 RVA: 0x0001AABF File Offset: 0x00019ABF
		public RawXML(string xml)
		{
			this.a = xml;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0001AAC8 File Offset: 0x00019AC8
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0001AAD0 File Offset: 0x00019AD0
		public string XML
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

		// Token: 0x06000250 RID: 592 RVA: 0x0001AAD9 File Offset: 0x00019AD9
		public override int GetHashCode()
		{
			return this.a.GetHashCode();
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0001AAE6 File Offset: 0x00019AE6
		public override bool Equals(object obj)
		{
			return ((RawXML)obj).a == this.a;
		}

		// Token: 0x0400023C RID: 572
		private string a;
	}
}
