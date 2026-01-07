using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x0200001B RID: 27
	[ComVisible(false)]
	[TypeConverter(typeof(JanusLayoutReferenceConverter))]
	public class JanusLayoutReference : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00017478 File Offset: 0x00016478
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00017480 File Offset: 0x00016480
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00017483 File Offset: 0x00016483
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00017488 File Offset: 0x00016488
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎᒲᓍ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue = info[global::a.a("ᒲᓗᓜᓝᓊᓗᓌᓎ")];
			if (propertyValue != null)
			{
				this.a = propertyValue.a();
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000174E4 File Offset: 0x000164E4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎᒲᓍ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(new PropertyValue(global::a.a("ᒲᓗᓜᓝᓊᓗᓌᓎ"), this.a)
				{
					a = true
				});
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00017541 File Offset: 0x00016541
		internal JanusLayoutReference()
		{
			this.a = global::a.a("");
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00017559 File Offset: 0x00016559
		public JanusLayoutReference(string referenceId)
		{
			this.a = referenceId;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00017568 File Offset: 0x00016568
		public JanusLayoutReference(string referenceId, object instance)
		{
			this.a = referenceId;
			this.a = instance;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0001757E File Offset: 0x0001657E
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00017586 File Offset: 0x00016586
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ReferenceId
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0001758F File Offset: 0x0001658F
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00017597 File Offset: 0x00016597
		public object Instance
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

		// Token: 0x04000217 RID: 535
		private string a;

		// Token: 0x04000218 RID: 536
		private object a;
	}
}
