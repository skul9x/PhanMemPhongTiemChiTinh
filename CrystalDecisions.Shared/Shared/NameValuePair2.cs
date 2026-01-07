using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000DB RID: 219
	[CLSCompliant(true)]
	[XmlRoot]
	public class NameValuePair2
	{
		// Token: 0x0600028D RID: 653 RVA: 0x0000871A File Offset: 0x0000771A
		public NameValuePair2()
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00008733 File Offset: 0x00007733
		public NameValuePair2(object oName, object oValue)
		{
			this.m_Name = oName;
			this.m_Value = oValue;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000875C File Offset: 0x0000775C
		// (set) Token: 0x06000290 RID: 656 RVA: 0x00008774 File Offset: 0x00007774
		[XmlElement("NameString", typeof(string), IsNullable = true)]
		public object Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00008780 File Offset: 0x00007780
		// (set) Token: 0x06000292 RID: 658 RVA: 0x00008798 File Offset: 0x00007798
		[XmlElement("ValueDecimal", typeof(decimal), IsNullable = false)]
		[XmlElement("ValueString", typeof(string), IsNullable = true)]
		[XmlElement("ValueUInt64", typeof(ulong), IsNullable = false)]
		[XmlElement("ValueDbAttributes", typeof(DbConnectionAttributes), IsNullable = true)]
		[XmlElement("ValueBoolean", typeof(bool), IsNullable = false)]
		[XmlElement("ValueByte", typeof(byte), IsNullable = false)]
		[XmlElement("ValueSByte", typeof(sbyte), IsNullable = false)]
		[XmlElement("ValueChar", typeof(char), IsNullable = false)]
		[XmlElement("ValueDouble", typeof(double), IsNullable = false)]
		[XmlElement("ValueSingle", typeof(float), IsNullable = false)]
		[XmlElement("ValueInt16", typeof(short), IsNullable = false)]
		[XmlElement("ValueUInt16", typeof(ushort), IsNullable = false)]
		[XmlElement("ValueInt32", typeof(int), IsNullable = false)]
		[XmlElement("ValueUInt32", typeof(uint), IsNullable = false)]
		[XmlElement("ValueInt64", typeof(long), IsNullable = false)]
		public object Value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x04000BC3 RID: 3011
		protected object m_Name = null;

		// Token: 0x04000BC4 RID: 3012
		protected object m_Value = null;
	}
}
